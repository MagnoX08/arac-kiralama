using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using arackira.Data;
using arackira.Models;

namespace arackira.Services
{
    /// <summary>
    /// Ayni yerel agdaki (LAN) mobil tarayicilara hizmet veren gomulu HttpListener web sunucusu.
    /// </summary>
    public sealed class YerelWebSunucusu : IDisposable
    {
        private readonly AyarlarServisi _ayarlar;
        private readonly OturumYoneticisi _oturumYoneticisi;
        private readonly YakinlikKontrolu _yakinlikKontrolu;
        private readonly AracDeposu _aracDeposu;
        private readonly MusteriDeposu _musteriDeposu;
        private readonly KiralamaDeposu _kiralamaDeposu;
        private readonly RaporDeposu _raporDeposu;
        private readonly PlakaAksiyonServisi _plakaServisi;

        private HttpListener _listener;
        private CancellationTokenSource _cts;
        private bool _disposed;

        public bool Calisiyor => _listener != null && _listener.IsListening;
        public bool FallbackModu { get; private set; }
        public string DinlenenPrefix { get; private set; }
        public string SonHata { get; private set; }

        public YerelWebSunucusu(
            AyarlarServisi ayarlar,
            OturumYoneticisi oturumYoneticisi,
            YakinlikKontrolu yakinlikKontrolu,
            AracDeposu aracDeposu,
            MusteriDeposu musteriDeposu,
            KiralamaDeposu kiralamaDeposu,
            RaporDeposu raporDeposu,
            PlakaAksiyonServisi plakaServisi)
        {
            _ayarlar = ayarlar;
            _oturumYoneticisi = oturumYoneticisi;
            _yakinlikKontrolu = yakinlikKontrolu;
            _aracDeposu = aracDeposu;
            _musteriDeposu = musteriDeposu;
            _kiralamaDeposu = kiralamaDeposu;
            _raporDeposu = raporDeposu;
            _plakaServisi = plakaServisi;
        }

        public void Baslat()
        {
            if (Calisiyor) return;

            _cts = new CancellationTokenSource();
            FallbackModu = false;
            if (!DinlemeyiDene($"http://+:{_ayarlar.LanPort}/") &&
                !DinlemeyiDene($"http://*:{_ayarlar.LanPort}/"))
            {
                string ilkHata = SonHata;
                string urlAclBilgi = TeshisBilgisiGetir();
                if (DinlemeyiDene($"http://localhost:{_ayarlar.LanPort}/"))
                {
                    FallbackModu = true;
                    SonHata = $"LAN dinleme izni yok ({ilkHata}). Sadece localhost baglandi; telefondan PC IP'sine istek atilirsa HTTP 400 Invalid Hostname doner. Cozum: lan_izin_ac.bat dosyasini Yonetici olarak calistirin.\n{urlAclBilgi}";
                }
                else
                {
                    SonHata = $"Web sunucusu hicbir adreste baslatilamadi ({ilkHata}).\n{urlAclBilgi}";
                }
            }

            if (Calisiyor)
            {
                Task.Run(() => DinlemeDongusu(_cts.Token));
            }
        }

        private string TeshisBilgisiGetir()
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "netsh",
                    Arguments = $"http show urlacl url=http://+:{_ayarlar.LanPort}/",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using (var proc = System.Diagnostics.Process.Start(psi))
                {
                    string cikti = proc.StandardOutput.ReadToEnd();
                    proc.WaitForExit(2000);
                    bool kayitli = cikti.IndexOf($":{_ayarlar.LanPort}/", StringComparison.OrdinalIgnoreCase) >= 0;
                    return kayitli
                        ? $"Teshis: URLACL kaydi gorunuyor ancak port/yetki cakismasi var (netsh http show urlacl)."
                        : $"Teshis: http://+:{_ayarlar.LanPort}/ icin URLACL kaydi bulunamadi.";
                }
            }
            catch
            {
                return $"Teshis: netsh urlacl durumu okunamadi.";
            }
        }

        private bool DinlemeyiDene(string prefix)
        {
            try
            {
                var l = new HttpListener();
                l.Prefixes.Add(prefix);
                l.Start();
                _listener = l;
                DinlenenPrefix = prefix;
                SonHata = null;
                return true;
            }
            catch (Exception ex)
            {
                SonHata = ex.Message;
                return false;
            }
        }

        private async Task DinlemeDongusu(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested && _listener != null && _listener.IsListening)
            {
                try
                {
                    HttpListenerContext ctx = await _listener.GetContextAsync().ConfigureAwait(false);
                    _ = Task.Run(() => IstegiIsle(ctx), ct);
                }
                catch (HttpListenerException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    SonHata = "Dinleme dongusu hatasi: " + ex.Message;
                }
            }
        }

        private void IstegiIsle(HttpListenerContext ctx)
        {
            HttpListenerRequest req = ctx.Request;
            HttpListenerResponse res = ctx.Response;
            try
            {
                string path = (req.Url?.AbsolutePath ?? "/").TrimEnd('/');
                if (string.IsNullOrEmpty(path)) path = "/";

                if (req.HttpMethod == "GET" && path == "/")
                {
                    HtmlYaz(res, 200, MobilWebSayfasi.HtmlGetir());
                    return;
                }

                if (req.HttpMethod == "GET" && path.StartsWith("/q/", StringComparison.OrdinalIgnoreCase))
                {
                    string kisaKod = path.Substring(3).Trim('/');
                    res.StatusCode = 302;
                    res.RedirectLocation = "/?loginCode=" + Uri.EscapeDataString(kisaKod);
                    res.Close();
                    return;
                }

                // Tum /api/* isteklerinde birincil LAN/subnet + ikincil Haversine yakinlik kontrolu
                string bodyText = BodyOku(req);
                JsonElement? bodyJson = JsonParse(bodyText);
                (double? lat, double? lon) = KonumCikar(req, bodyJson);

                IPAddress istemciIp = req.RemoteEndPoint?.Address;
                if (!_yakinlikKontrolu.ErisimDogrula(istemciIp, lat, lon, out string yakinlikHatasi))
                {
                    JsonYaz(res, 403, new { hata = yakinlikHatasi });
                    return;
                }

                if (req.HttpMethod == "GET" && path == "/api/health")
                {
                    JsonYaz(res, 200, new
                    {
                        durum = "OK",
                        port = _ayarlar.LanPort,
                        ip = YakinlikKontrolu.NormalizeIp(istemciIp)?.ToString(),
                        lanAktif = !FallbackModu
                    });
                    return;
                }

                if (req.HttpMethod == "GET" && path == "/api/auth/desktop-status")
                {
                    string kod = req.QueryString["code"];
                    BekleyenMasaustuTalebi talep = _oturumYoneticisi.MasaustuTalepDurumu(kod);
                    if (talep == null)
                    {
                        JsonYaz(res, 404, new { hata = "Giris talebi bulunamadi." });
                        return;
                    }
                    JsonYaz(res, 200, new
                    {
                        code = talep.Kod,
                        onaylandi = talep.OnaylananOturum != null,
                        suresiDoldu = talep.SuresiDolduMu,
                        rol = talep.OnaylananOturum?.Rol.ToString(),
                        kullaniciAdi = talep.OnaylananOturum?.KullaniciAdi
                    });
                    return;
                }

                if (req.HttpMethod == "POST" && path == "/api/auth/desktop-approve")
                {
                    string kod = JsonStr(bodyJson, "code");
                    string rolStr = JsonStr(bodyJson, "rol");
                    string parola = JsonStr(bodyJson, "parola");
                    string kullaniciAdi = JsonStr(bodyJson, "kullaniciAdi");
                    string ehliyetNo = JsonStr(bodyJson, "ehliyetNo");

                    OturumBilgisi mevcutMobil = TokenCikarVeDogrula(req);
                    KullaniciRolu rol = KullaniciRolu.Yonetici;
                    if (!string.IsNullOrWhiteSpace(rolStr) && !Enum.TryParse(rolStr, true, out rol))
                    {
                        JsonYaz(res, 400, new { hata = "Gecersiz rol secimi." });
                        return;
                    }

                    Musteri dogrulanmisMusteri = null;
                    if (mevcutMobil == null && rol == KullaniciRolu.Musteri)
                    {
                        if (_musteriDeposu == null)
                        {
                            JsonYaz(res, 500, new { hata = "Musteri dogrulama deposu hazir degil." });
                            return;
                        }
                        dogrulanmisMusteri = _musteriDeposu.MusteriKimlikDogrula(ehliyetNo, parola);
                    }

                    OturumBilgisi onaylanan = _oturumYoneticisi.MasaustuTalebiOnayla(
                        kod, rol, parola, kullaniciAdi, mevcutMobil, dogrulanmisMusteri);
                    JsonYaz(res, 200, new
                    {
                        mesaj = $"PC girisi onaylandi ({onaylanan.Rol}).",
                        rol = onaylanan.Rol.ToString(),
                        token = onaylanan.Token,
                        kisaKod = onaylanan.KisaKod,
                        musteriId = onaylanan.BagliMusteriId,
                        adSoyad = onaylanan.BagliMusteriAd,
                        ehliyetNo = onaylanan.BagliEhliyetNo
                    });
                    return;
                }

                if (req.HttpMethod == "POST" && path == "/api/auth/login")
                {
                    string rolStr = JsonStr(bodyJson, "rol");
                    string parola = JsonStr(bodyJson, "parola");
                    string ehliyetNo = JsonStr(bodyJson, "ehliyetNo");
                    if (!Enum.TryParse(rolStr, true, out KullaniciRolu rol))
                    {
                        JsonYaz(res, 400, new { hata = "Gecersiz rol secimi." });
                        return;
                    }

                    OturumBilgisi o;
                    if (rol == KullaniciRolu.Musteri)
                    {
                        if (string.IsNullOrWhiteSpace(ehliyetNo) || string.IsNullOrWhiteSpace(parola))
                            throw new UnauthorizedAccessException("Ehliyet numarasi ve kisisel parola zorunludur.");
                        if (_musteriDeposu == null)
                        {
                            JsonYaz(res, 500, new { hata = "Musteri dogrulama deposu hazir degil." });
                            return;
                        }
                        Musteri m = _musteriDeposu.MusteriKimlikDogrula(ehliyetNo, parola);
                        o = _oturumYoneticisi.GirisYapMusteri(m, "MobilWeb");
                    }
                    else
                    {
                        o = _oturumYoneticisi.GirisYap(rol, parola, rol.ToString(), "MobilWeb");
                    }

                    JsonYaz(res, 200, new
                    {
                        token = o.Token,
                        kisaKod = o.KisaKod,
                        rol = o.Rol.ToString(),
                        bitis = o.BitisZamani,
                        musteriId = o.BagliMusteriId,
                        adSoyad = o.BagliMusteriAd,
                        ehliyetNo = o.BagliEhliyetNo
                    });
                    return;
                }

                if (req.HttpMethod == "POST" && path == "/api/auth/sync")
                {
                    string kod = JsonStr(bodyJson, "kod");
                    OturumBilgisi o = _oturumYoneticisi.KisaKodIleSenkronizeEt(kod, "MobilWeb");
                    JsonYaz(res, 200, new
                    {
                        token = o.Token,
                        kisaKod = o.KisaKod,
                        rol = o.Rol.ToString(),
                        bitis = o.BitisZamani,
                        musteriId = o.BagliMusteriId,
                        adSoyad = o.BagliMusteriAd,
                        ehliyetNo = o.BagliEhliyetNo
                    });
                    return;
                }

                // Korumali endpointler icin oturum token dogrulamasi
                OturumBilgisi oturum = TokenCikarVeDogrula(req);
                YetkiKontrolu.OturumZorunlu(oturum);

                if (req.HttpMethod == "GET" && path == "/api/araclar")
                {
                    bool sadeceMusait = oturum.Rol == KullaniciRolu.Musteri;
                    List<Arac> liste = _aracDeposu.TumAraclariGetir(0, sadeceMusait);
                    var sonuc = new List<object>();
                    foreach (Arac a in liste)
                    {
                        sonuc.Add(new
                        {
                            aracId = a.AracId,
                            plaka = a.Plaka,
                            turKodu = a.TurKodu,
                            turAdi = a.TurAdi(),
                            markaModel = a.MarkaModel,
                            yil = a.Yil,
                            gunlukFiyat = a.GunlukTemelUcret(),
                            durumKodu = a.DurumKodu,
                            durumAdi = DurumAdi(a.DurumKodu)
                        });
                    }
                    JsonYaz(res, 200, new { araclar = sonuc });
                    return;
                }

                if (req.HttpMethod == "GET" && path == "/api/musteriler")
                {
                    YetkiKontrolu.YoneticiZorunlu(oturum, "Musteri listesi");
                    List<Musteri> musteriler = _musteriDeposu.TumMusterileriGetir();
                    var sonuc = new List<object>();
                    foreach (Musteri m in musteriler)
                    {
                        sonuc.Add(new { musteriId = m.MusteriId, adSoyad = m.AdSoyad, ehliyetNo = m.EhliyetNo });
                    }
                    JsonYaz(res, 200, new { musteriler = sonuc });
                    return;
                }

                if (req.HttpMethod == "GET" && path == "/api/musterim/kiralamalar")
                {
                    if (!oturum.BagliMusteriId.HasValue)
                        throw new UnauthorizedAccessException("Bu uc nokta yalnizca oturum acmis musteri hesabi icindir.");

                    DataTable dt = _kiralamaDeposu.MusteriKiralamalariniGetir(oturum.BagliMusteriId.Value);
                    var liste = new List<object>();
                    foreach (DataRow row in dt.Rows)
                    {
                        liste.Add(new
                        {
                            kiralamaId = Convert.ToInt32(row["Kiralama ID"]),
                            plaka = row["Plaka"].ToString(),
                            arac = row["Arac"].ToString(),
                            alis = Convert.ToDateTime(row["Alis Tarihi"]).ToString("yyyy-MM-dd"),
                            iade = Convert.ToDateTime(row["Planlanan Iade"]).ToString("yyyy-MM-dd"),
                            durum = row["Durum"].ToString(),
                            tutar = Convert.ToDecimal(row["Toplam Tutar (TL)"])
                        });
                    }
                    JsonYaz(res, 200, new { kiralamalar = liste });
                    return;
                }

                if (req.HttpMethod == "POST" && path == "/api/musterim/sifre")
                {
                    if (!oturum.BagliMusteriId.HasValue)
                        throw new UnauthorizedAccessException("Sifre guncelleme icin musteri oturumu gereklidir.");

                    string eski = JsonStr(bodyJson, "eskiSifre");
                    string yeni = JsonStr(bodyJson, "yeniSifre");
                    _musteriDeposu.MusteriSifreGuncelle(oturum.BagliMusteriId.Value, eski, yeni, oturum, "MobilWeb");
                    JsonYaz(res, 200, new { mesaj = "Parolaniz basariyla guncellendi." });
                    return;
                }

                if (req.HttpMethod == "GET" && path == "/api/araclar/plaka")
                {
                    string ham = req.QueryString["plaka"];
                    PlakaEslesmeSonucu es = _plakaServisi.PlakaAra(ham);
                    if (es.Arac == null)
                    {
                        JsonYaz(res, 200, new
                        {
                            bulundu = false,
                            normalizePlaka = es.Analiz.NormalizePlaka,
                            uyarilar = es.Analiz.Uyarilar,
                            oneriler = es.Analiz.Oneriler
                        });
                        return;
                    }

                    object aktifObj = es.AktifKiralama == null ? null : new
                    {
                        kiralamaId = Convert.ToInt32(es.AktifKiralama["kiralama_id"]),
                        musteri = es.AktifKiralama["ad_soyad"].ToString(),
                        planlananIade = Convert.ToDateTime(es.AktifKiralama["planlanan_iade_tarihi"]).ToString("yyyy-MM-dd")
                    };

                    JsonYaz(res, 200, new
                    {
                        bulundu = true,
                        normalizePlaka = es.Analiz.NormalizePlaka,
                        uyarilar = es.Analiz.Uyarilar,
                        oneriler = es.Analiz.Oneriler,
                        arac = new
                        {
                            aracId = es.Arac.AracId,
                            plaka = es.Arac.Plaka,
                            turAdi = es.Arac.TurAdi(),
                            markaModel = es.Arac.MarkaModel,
                            yil = es.Arac.Yil,
                            gunlukFiyat = es.Arac.GunlukTemelUcret(),
                            durumKodu = es.Arac.DurumKodu,
                            durumAdi = DurumAdi(es.Arac.DurumKodu)
                        },
                        aktifKiralama = aktifObj
                    });
                    return;
                }

                if (req.HttpMethod == "POST" && path == "/api/kiralama")
                {
                    int aracId = JsonInt(bodyJson, "aracId");
                    int musteriId = JsonInt(bodyJson, "musteriId");
                    DateTime alis = JsonDate(bodyJson, "alisTarihi") ?? DateTime.Today;
                    DateTime iade = JsonDate(bodyJson, "planlananIade") ?? DateTime.Today.AddDays(3);
                    string odeme = JsonStr(bodyJson, "odemeYontemi") ?? "Kredi Karti";

                    if (oturum.Rol == KullaniciRolu.Musteri)
                    {
                        if (!oturum.BagliMusteriId.HasValue)
                            throw new UnauthorizedAccessException("Musteri kimlik baglantisi gecersiz.");
                        if (musteriId > 0 && musteriId != oturum.BagliMusteriId.Value)
                            throw new UnauthorizedAccessException("Musteri rolunde baska bir musteri adina kiralama yapilamaz.");
                        musteriId = oturum.BagliMusteriId.Value;
                    }

                    Arac seciliArac = null;
                    foreach (Arac a in _aracDeposu.TumAraclariGetir())
                        if (a.AracId == aracId) { seciliArac = a; break; }

                    Musteri seciliMusteri = _musteriDeposu.MusteriIdyeGoreGetir(musteriId);

                    if (seciliArac == null || seciliMusteri == null)
                    {
                        JsonYaz(res, 400, new { hata = "Arac veya musteri bulunamadi." });
                        return;
                    }

                    bool cakisma = _kiralamaDeposu.TarihCakismasiVarMi(seciliArac.AracId, alis, iade);
                    var kiralama = new Kiralama(seciliMusteri, seciliArac, alis, iade, cakisma);
                    int kid = _kiralamaDeposu.KiralamaOlustur(kiralama, odeme, oturum, "MobilWeb");
                    JsonYaz(res, 200, new { mesaj = $"Kiralama #{kid} olusturuldu. Tutar: {kiralama.HesaplananTemelTutar}" });
                    return;
                }

                if (req.HttpMethod == "POST" && path == "/api/plaka/aksiyon")
                {
                    YetkiKontrolu.YoneticiZorunlu(oturum, "Plaka aksiyonu");

                    string mesaj = _plakaServisi.AksiyonUygula(
                        oturum,
                        "MobilWeb",
                        JsonStr(bodyJson, "plaka"),
                        JsonStr(bodyJson, "aksiyon"),
                        JsonIntNullable(bodyJson, "musteriId"),
                        JsonDate(bodyJson, "alisTarihi"),
                        JsonDate(bodyJson, "planlananIade"),
                        JsonStr(bodyJson, "odemeYontemi"),
                        JsonDate(bodyJson, "gercekIade"),
                        JsonDecimal(bodyJson, "ekUcret"),
                        JsonStr(bodyJson, "notlar"),
                        JsonDecimal(bodyJson, "bakimMaliyeti"));

                    JsonYaz(res, 200, new { mesaj });
                    return;
                }

                if (req.HttpMethod == "GET" && path == "/api/loglar")
                {
                    YetkiKontrolu.YoneticiZorunlu(oturum, "Islem loglari");
                    DataTable dt = _raporDeposu.IslemLoglariGetir(25);
                    var loglar = new List<object>();
                    foreach (DataRow row in dt.Rows)
                    {
                        loglar.Add(new
                        {
                            kaynak = row["Kaynak"].ToString(),
                            islem = row["Islem"].ToString(),
                            detay = row["Detay"].ToString(),
                            zaman = Convert.ToDateTime(row["Zaman"]).ToString("yyyy-MM-dd HH:mm:ss")
                        });
                    }
                    JsonYaz(res, 200, new { loglar });
                    return;
                }

                JsonYaz(res, 404, new { hata = "Endpoint bulunamadi." });
            }
            catch (UnauthorizedAccessException ex)
            {
                JsonYaz(res, 403, new { hata = ex.Message });
            }
            catch (Exception ex)
            {
                JsonYaz(res, 400, new { hata = ex.Message });
            }
        }

        private OturumBilgisi TokenCikarVeDogrula(HttpListenerRequest req)
        {
            string auth = req.Headers["Authorization"];
            if (!string.IsNullOrWhiteSpace(auth) && auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return _oturumYoneticisi.TokenDogrula(auth.Substring(7));

            string headerToken = req.Headers["X-Session-Token"];
            return _oturumYoneticisi.TokenDogrula(headerToken);
        }

        private const int MaksGovdeBoyutuByte = 1024 * 1024; // 1 MB

        private static string BodyOku(HttpListenerRequest req)
        {
            if (!req.HasEntityBody) return string.Empty;
            if (req.ContentLength64 > MaksGovdeBoyutuByte)
                throw new InvalidOperationException("Istek govdesi maksimum 1 MB sinirini asiyor.");

            Encoding enc = req.ContentEncoding ?? Encoding.UTF8;
            using (var ms = new MemoryStream())
            {
                byte[] buffer = new byte[8192];
                int okunan;
                int toplam = 0;
                while ((okunan = req.InputStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    toplam += okunan;
                    if (toplam > MaksGovdeBoyutuByte)
                        throw new InvalidOperationException("Istek govdesi maksimum 1 MB sinirini asiyor.");
                    ms.Write(buffer, 0, okunan);
                }
                return enc.GetString(ms.ToArray());
            }
        }

        private static JsonElement? JsonParse(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(text))
                    return doc.RootElement.Clone();
            }
            catch
            {
                return null;
            }
        }

        private static (double?, double?) KonumCikar(HttpListenerRequest req, JsonElement? json)
        {
            double? lat = DoubleParseNullable(req.Headers["X-Geo-Lat"]);
            double? lon = DoubleParseNullable(req.Headers["X-Geo-Lon"]);

            if (!lat.HasValue && json.HasValue && json.Value.TryGetProperty("lat", out JsonElement latEl) && latEl.ValueKind == JsonValueKind.Number)
                lat = latEl.GetDouble();
            if (!lon.HasValue && json.HasValue && json.Value.TryGetProperty("lon", out JsonElement lonEl) && lonEl.ValueKind == JsonValueKind.Number)
                lon = lonEl.GetDouble();

            return (lat, lon);
        }

        private static double? DoubleParseNullable(string s)
        {
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : (double?)null;
        }

        private static string JsonStr(JsonElement? el, string prop)
        {
            if (!el.HasValue || el.Value.ValueKind != JsonValueKind.Object) return null;
            return el.Value.TryGetProperty(prop, out JsonElement p) && p.ValueKind == JsonValueKind.String ? p.GetString() : null;
        }

        private static int JsonInt(JsonElement? el, string prop) => JsonIntNullable(el, prop) ?? 0;

        private static int? JsonIntNullable(JsonElement? el, string prop)
        {
            if (!el.HasValue || el.Value.ValueKind != JsonValueKind.Object) return null;
            if (!el.Value.TryGetProperty(prop, out JsonElement p)) return null;
            if (p.ValueKind == JsonValueKind.Number && p.TryGetInt32(out int val)) return val;
            return null;
        }

        private static decimal JsonDecimal(JsonElement? el, string prop)
        {
            if (!el.HasValue || el.Value.ValueKind != JsonValueKind.Object) return 0m;
            if (!el.Value.TryGetProperty(prop, out JsonElement p)) return 0m;
            return p.ValueKind == JsonValueKind.Number && p.TryGetDecimal(out decimal val) ? val : 0m;
        }

        private static DateTime? JsonDate(JsonElement? el, string prop)
        {
            string s = JsonStr(el, prop);
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (DateTime.TryParseExact(s.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime exact))
                return exact.Date;
            return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime d) ? d.Date : (DateTime?)null;
        }

        private static string DurumAdi(int durumKodu)
        {
            switch (durumKodu)
            {
                case 1: return "Musait";
                case 2: return "Kirada";
                default: return "Bakimda";
            }
        }

        private static void HtmlYaz(HttpListenerResponse res, int status, string html)
        {
            byte[] buf = Encoding.UTF8.GetBytes(html);
            res.StatusCode = status;
            res.ContentType = "text/html; charset=utf-8";
            res.ContentLength64 = buf.Length;
            res.OutputStream.Write(buf, 0, buf.Length);
            res.Close();
        }

        private static void JsonYaz(HttpListenerResponse res, int status, object payload)
        {
            string json = JsonSerializer.Serialize(payload);
            byte[] buf = Encoding.UTF8.GetBytes(json);
            res.StatusCode = status;
            res.ContentType = "application/json; charset=utf-8";
            res.ContentLength64 = buf.Length;
            res.OutputStream.Write(buf, 0, buf.Length);
            res.Close();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            try { _cts?.Cancel(); } catch { }
            try { _listener?.Stop(); } catch { }
            try { _listener?.Close(); } catch { }
            _cts?.Dispose();
        }
    }
}
