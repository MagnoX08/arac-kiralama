using System;
using System.Net;
using System.Net.Http;
using System.Text;
using arackira.Models;
using arackira.Services;

namespace arackira.Tests
{
    public static class OopDogrulamaTestleri
    {
        public static int TumBirimKontrolleriniCalistir()
        {
            int testSayisi = 0;

            // 1. Kalitim ve cok bicimlilik (Arac -> Otomobil, Minibus, Kamyonet)
            Arac oto = new Otomobil("34TEST01", "Corolla", 2023, 1.1m, 1000m, DateTime.Today);
            Arac minibus = new Minibus("34TEST02", "Sprinter", 2022, 16, 2000m, DateTime.Today);
            Arac kamyonet = new Kamyonet("34TEST03", "Daily", 2023, 3500m, 2000m, DateTime.Today);

            Dogrula(oto.UcretHesapla(7) == 6930m, "Otomobil 7 gun %10 indirim testi"); testSayisi++;
            Dogrula(minibus.GunlukTemelUcret() == 2210m, "Minibus koltuk farki testi"); testSayisi++;
            Dogrula(kamyonet.GunlukTemelUcret() == 2360m, "Kamyonet tonaj farki testi"); testSayisi++;

            // 2. Sure ve Para operator asiri yukleme (+, -, *, ==, !=, <, >)
            Sure s1 = new Sure(3);
            Sure s2 = new Sure(4);
            Dogrula((s1 + s2).Gun == 7, "Sure + operatoru"); testSayisi++;
            Dogrula((s2 - s1).Gun == 1, "Sure - operatoru"); testSayisi++;
            Dogrula((s1 * 3).Gun == 9 && (2 * s2).Gun == 8, "Sure * operatoru"); testSayisi++;
            Dogrula(s1 != s2 && s2 > s1 && s1 < s2 && new Sure(3) == s1, "Sure karsilastirma operatorleri"); testSayisi++;

            Para p1 = new Para(1500m);
            Para p2 = new Para(350m);
            Dogrula((p1 + p2).Tutar == 1850m && (p1 - p2).Tutar == 1150m, "Para +/- operatorleri"); testSayisi++;
            Dogrula((p1 * 2m).Tutar == 3000m && (2m * p2).Tutar == 700m, "Para * operatoru"); testSayisi++;
            Dogrula(p1 != p2 && p1 > p2 && p2 < p1 && new Para(1500m) == p1, "Para karsilastirma operatorleri"); testSayisi++;

            // 3. Musteri asiri yuklenmis kurucular ve ArgumentException
            var m1 = new Musteri("Ali Veli", "EH9999");
            var m2 = new Musteri("Ayse Yilmaz", "EH8888", "05320000000", "Istanbul");
            var m3 = new Musteri("Mehmet Can", "EH7777", DateTime.Today.AddYears(2), "05330000000", "Ankara");
            Dogrula(m1.EhliyetGecerliMi(DateTime.Today) && m2.EhliyetGecerliMi(DateTime.Today) && m3.EhliyetGecerliMi(DateTime.Today), "Musteri kurucu testleri"); testSayisi++;

            HataBekle<ArgumentException>(() => new Musteri("Ab", "EH1234"), "Kisa ad soyad ArgumentException"); testSayisi++;
            HataBekle<ArgumentException>(() => new Musteri("Ali Veli", "12"), "Gecersiz ehliyet ArgumentException"); testSayisi++;

            // 4. Kiralama kurucusu musaitlik, tarih cakismasi, gecmis tarih ve ehliyet kontrolleri
            var k1 = new Kiralama(m1, oto, DateTime.Today, DateTime.Today.AddDays(3), false);
            Dogrula(k1.PlanlananSure.Gun == 3 && k1.HesaplananTemelTutar.Tutar == 3300m, "Gecerli kiralama olusturma"); testSayisi++;

            HataBekle<InvalidOperationException>(() => new Kiralama(m1, oto, DateTime.Today, DateTime.Today.AddDays(2), true), "Tarih cakismasi engeli"); testSayisi++;
            oto.DurumKodu = 2;
            HataBekle<InvalidOperationException>(() => new Kiralama(m1, oto, DateTime.Today, DateTime.Today.AddDays(2), false), "Kiradaki arac kiralama engeli"); testSayisi++;
            oto.DurumKodu = 1;
            HataBekle<ArgumentException>(() => new Kiralama(m1, oto, DateTime.Today.AddDays(-1), DateTime.Today.AddDays(2), false), "Gecmis tarih kiralama engeli"); testSayisi++;
            var suresiBitenMusteri = new Musteri("Veli Can", "EH5555", DateTime.Today.AddDays(1), "05321112233", "Izmir");
            HataBekle<ArgumentException>(() => new Kiralama(suresiBitenMusteri, oto, DateTime.Today, DateTime.Today.AddDays(5), false), "Ehliyet suresi yetersiz engeli"); testSayisi++;

            // 5. Plaka normalizasyonu ve 0/O, 1/I, 8/B OCR uyarisi
            PlakaAnalizSonucu analiz = PlakaNormalizer.AnalizEt(" 34-akr 01 ");
            Dogrula(analiz.NormalizePlaka == "34AKR01" && analiz.BelirsizlikVarMi, "Plaka normalizasyonu ve OCR uyarisi"); testSayisi++;
            PlakaAnalizSonucu analiz2 = PlakaNormalizer.AnalizEt("O6AKR1O1");
            Dogrula(analiz2.Oneriler.Contains("06AKR101"), "Il/numara bolumu O->0 duzeltme onerisi"); testSayisi++;

            // 6. Guvenlik hash/dogrulama ve Rol bazli yetki kontrolu
            string hash = GuvenlikYardimcisi.HashOlustur("GizliParola42!");
            Dogrula(GuvenlikYardimcisi.ParolaDogrula("GizliParola42!", hash), "Tuzlu SHA-256 dogrulama"); testSayisi++;
            Dogrula(!GuvenlikYardimcisi.ParolaDogrula("YanlisParola", hash), "Yanlis parola reddi"); testSayisi++;

            var ayarlar = new AyarlarServisi("Server=(localdb)\\MSSQLLocalDB;Database=arackira_v2;Trusted_Connection=True;", 5080, 41.0082, 28.9784, 500, false, 30, hash, hash);
            var oturumYon = new OturumYoneticisi(ayarlar);
            m1.MusteriId = 101;
            m2.MusteriId = 202;
            OturumBilgisi musteriOturum = oturumYon.GirisYapMusteri(m1, "Test");
            OturumBilgisi yoneticiOturum = oturumYon.GirisYap(KullaniciRolu.Yonetici, "GizliParola42!", "TestYonetici", "Test");

            // Genel rol-bazli musteri girisi engellenmeli (Ehliyet No + Kisisel Parola zorunlu)
            HataBekle<UnauthorizedAccessException>(() => oturumYon.GirisYap(KullaniciRolu.Musteri, "GizliParola42!", "Musteri", "Test"), "Genel musteri rol parolasi engeli"); testSayisi++;
            Dogrula(musteriOturum.BagliMusteriId == 101 && musteriOturum.BagliEhliyetNo == "EH9999", "Musteri oturumunda BagliMusteriId ve EhliyetNo saklanmasi"); testSayisi++;

            // Musteri veri izolasyonu: kendi disindaki musteri ID ile kiralama engellenmeli
            var sahteKiralama = new Kiralama(m2, oto, DateTime.Today, DateTime.Today.AddDays(2), false);
            var testDb = new arackira.Data.VeriTabani(ayarlar.BaglantiDizesi);
            var testKiralamaDepo = new arackira.Data.KiralamaDeposu(testDb);
            HataBekle<UnauthorizedAccessException>(() => testKiralamaDepo.KiralamaOlustur(sahteKiralama, "Nakit", musteriOturum, "Test"), "Musteri baska musteri ID ile kiralama engeli"); testSayisi++;

            HataBekle<UnauthorizedAccessException>(() => YetkiKontrolu.YoneticiZorunlu(musteriOturum, "Plaka aksiyonu"), "Musteri rolunun yonetici islemine erisememesi"); testSayisi++;
            YetkiKontrolu.YoneticiZorunlu(yoneticiOturum, "Plaka aksiyonu"); testSayisi++;

            // 7. Yakinlik kontrolu (Subnet + Haversine)
            var yakinlik = new YakinlikKontrolu(ayarlar);
            Dogrula(yakinlik.ErisimDogrula(IPAddress.Loopback, 41.0082, 28.9784, out _), "Loopback + merkez koordinat izni"); testSayisi++;
            Dogrula(!yakinlik.ErisimDogrula(IPAddress.Loopback, 41.0500, 29.0500, out string mesafeHata) && mesafeHata.Contains("Konum esigi asildi"), "Haversine mesafe esigi reddi"); testSayisi++;
            Dogrula(!yakinlik.ErisimDogrula(IPAddress.Parse("8.8.8.8"), null, null, out string agHata) && agHata.Contains("Ag uyusmazligi"), "Harici IP / ag uyusmazligi reddi"); testSayisi++;
            Dogrula(YakinlikKontrolu.NormalizeIp(IPAddress.Parse("::ffff:127.0.0.1")).Equals(IPAddress.Loopback), "IPv4-mapped IPv6 normalizasyonu"); testSayisi++;

            // 8. QR kod uretimi ve telefondan masaustu giris onay akisi
            using (var qrBmp = QrKodUretici.Olustur("http://192.168.1.10:5080/?loginCode=123456"))
            {
                Dogrula(qrBmp.Width > 50 && qrBmp.Height == qrBmp.Width, "Cevrimdisi QR Bitmap uretimi"); testSayisi++;
            }

            BekleyenMasaustuTalebi talep = oturumYon.MasaustuGirisTalebiOlustur();
            Dogrula(!string.IsNullOrEmpty(talep.Kod) && talep.OnaylananOturum == null, "Masaustu giris talebi olusturma"); testSayisi++;
            OturumBilgisi onayli = oturumYon.MasaustuTalebiOnayla(talep.Kod, KullaniciRolu.Yonetici, "GizliParola42!", "MobilAdmin");
            Dogrula(oturumYon.MasaustuTalepDurumu(talep.Kod).OnaylananOturum == onayli, "Telefondan masaustu giris onayi"); testSayisi++;

            // 9. Plaka normalizasyonu (07 EM 113, 01 AB 1234, 34 GG 5896)
            Dogrula(PlakaNormalizer.Normalize("07 EM 113") == "07EM113", "Plaka 07 EM 113 normalizasyonu"); testSayisi++;
            Dogrula(PlakaNormalizer.Normalize("01-AB-1234") == "01AB1234", "Plaka 01 AB 1234 normalizasyonu"); testSayisi++;
            Dogrula(PlakaNormalizer.Normalize("34 gg 5896") == "34GG5896", "Plaka 34 GG 5896 normalizasyonu"); testSayisi++;

            // 10. Canli HttpListener /api/health, gecerli/gecersiz loginCode ve sync uclari dogrulamasi
            int testPort = 5089;
            var testAyar = new AyarlarServisi("Server=localhost;Database=arackira_v2;Trusted_Connection=True;", testPort, 41.0082, 28.9784, 500, false, 30, hash, hash);
            var testOturum = new OturumYoneticisi(testAyar);
            var testYakinlik = new YakinlikKontrolu(testAyar);
            using (var testSunucu = new YerelWebSunucusu(testAyar, testOturum, testYakinlik, null, new arackira.Data.MusteriDeposu(testDb), testKiralamaDepo, null, null))
            {
                testSunucu.Baslat();
                if (testSunucu.Calisiyor)
                {
                    string baseUrl = testSunucu.FallbackModu
                        ? $"http://localhost:{testPort}"
                        : $"http://127.0.0.1:{testPort}";

                    using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(3) })
                    {
                        string mobilHtml = http.GetStringAsync($"{baseUrl}/?loginCode=123456").GetAwaiter().GetResult();
                        Dogrula(mobilHtml.Contains("PC Girisini Telefondan Onayla") && !mobilHtml.Contains("id=\"desktopApproveCard\" class=\"card card-highlight hidden\""), "Mobil HTML icinde PC onay karti her zaman gorunur"); testSayisi++;

                        string healthJson = http.GetStringAsync($"{baseUrl}/api/health").GetAwaiter().GetResult();
                        Dogrula(healthJson.Contains("\"durum\":\"OK\""), "Canli /api/health yaniti"); testSayisi++;

                        BekleyenMasaustuTalebi t2 = testOturum.MasaustuGirisTalebiOlustur();
                        var gecersizResp = http.GetAsync($"{baseUrl}/api/auth/desktop-status?code=000000").GetAwaiter().GetResult();
                        Dogrula((int)gecersizResp.StatusCode == 404, "Gecersiz loginCode 404 kontrolu"); testSayisi++;

                        var gecersizOnay = http.PostAsync($"{baseUrl}/api/auth/desktop-approve",
                            new StringContent("{\"code\":\"000000\",\"rol\":\"Yonetici\",\"parola\":\"GizliParola42!\"}", Encoding.UTF8, "application/json")).GetAwaiter().GetResult();
                        Dogrula((int)gecersizOnay.StatusCode == 403, "Gecersiz loginCode approve 403 kontrolu"); testSayisi++;

                        var gecerliResp = http.GetStringAsync($"{baseUrl}/api/auth/desktop-status?code={t2.Kod}").GetAwaiter().GetResult();
                        Dogrula(gecerliResp.Contains("\"onaylandi\":false"), "Bekleyen loginCode status kontrolu"); testSayisi++;

                        var approveBody = new StringContent(
                            $"{{\"code\":\"{t2.Kod}\",\"rol\":\"Yonetici\",\"parola\":\"GizliParola42!\",\"kullaniciAdi\":\"TestMobil\"}}",
                            Encoding.UTF8, "application/json");
                        var approveResp = http.PostAsync($"{baseUrl}/api/auth/desktop-approve", approveBody).GetAwaiter().GetResult();
                        Dogrula(approveResp.IsSuccessStatusCode, "Gecerli loginCode /api/auth/desktop-approve onayi"); testSayisi++;

                        string onaySonrasi = http.GetStringAsync($"{baseUrl}/api/auth/desktop-status?code={t2.Kod}").GetAwaiter().GetResult();
                        Dogrula(onaySonrasi.Contains("\"onaylandi\":true"), "Onay sonrasi desktop-status kontrolu"); testSayisi++;

                        // Yanlis parola ile login reddi (403)
                        var yanlisLogin = http.PostAsync($"{baseUrl}/api/auth/login",
                            new StringContent("{\"rol\":\"Yonetici\",\"parola\":\"Yanlis123\"}", Encoding.UTF8, "application/json")).GetAwaiter().GetResult();
                        Dogrula((int)yanlisLogin.StatusCode == 403, "Yanlis parola ile login reddi (403)"); testSayisi++;

                        // Musteri girisi Ehliyet No + Parola olmadan reddedilmeli (403/400)
                        var ehliyetsizMusteri = http.PostAsync($"{baseUrl}/api/auth/login",
                            new StringContent("{\"rol\":\"Musteri\",\"ehliyetNo\":\"\",\"parola\":\"Musteri123!\"}", Encoding.UTF8, "application/json")).GetAwaiter().GetResult();
                        Dogrula((int)ehliyetsizMusteri.StatusCode == 403 || (int)ehliyetsizMusteri.StatusCode == 400, "Ehliyet No olmadan musteri giris reddi"); testSayisi++;
                    }
                }
            }

            return testSayisi;
        }

        private static void Dogrula(bool kosul, string aciklama)
        {
            if (!kosul)
                throw new Exception("Dogrulama basarisiz: " + aciklama);
        }

        private static void HataBekle<TException>(Action islem, string aciklama) where TException : Exception
        {
            try
            {
                islem();
            }
            catch (TException)
            {
                return;
            }
            throw new Exception($"Beklenen {typeof(TException).Name} firlatilmadi: {aciklama}");
        }
    }
}
