using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using arackira.Models;

namespace arackira.Services
{
    public static class YetkiKontrolu
    {
        public static void YoneticiZorunlu(OturumBilgisi oturum, string islemAdi = "Bu islem")
        {
            if (oturum == null || oturum.SuresiDolduMu)
                throw new UnauthorizedAccessException("Oturum gecersiz veya suresi dolmus.");
            if (oturum.Rol != KullaniciRolu.Yonetici)
                throw new UnauthorizedAccessException($"{islemAdi} icin Yonetici yetkisi gereklidir. Mevcut rol: {oturum.Rol}");
        }

        public static void OturumZorunlu(OturumBilgisi oturum)
        {
            if (oturum == null || oturum.SuresiDolduMu)
                throw new UnauthorizedAccessException("Oturum gecersiz veya suresi dolmus.");
        }
    }

    public static class OturumBaglami
    {
        public static OturumBilgisi AktifMasaustuOturumu { get; set; }
    }

    public sealed class BekleyenMasaustuTalebi
    {
        public string Kod { get; }
        public DateTime OlusturmaZamani { get; }
        public DateTime BitisZamani { get; }
        public OturumBilgisi OnaylananOturum { get; set; }

        public bool SuresiDolduMu => DateTime.UtcNow >= BitisZamani;

        public BekleyenMasaustuTalebi(string kod, DateTime olusturma, DateTime bitis)
        {
            Kod = kod;
            OlusturmaZamani = olusturma;
            BitisZamani = bitis;
        }
    }

    /// <summary>
    /// PC girisi ile telefon web arayuzu arasinda ortak oturum token, 6 haneli senkronizasyon kodu
    /// ve telefondan QR/loginCode onay akisini yonetir.
    /// </summary>
    public sealed class OturumYoneticisi
    {
        private readonly AyarlarServisi _ayarlar;
        private readonly ConcurrentDictionary<string, OturumBilgisi> _tokenlar = new ConcurrentDictionary<string, OturumBilgisi>();
        private readonly ConcurrentDictionary<string, OturumBilgisi> _kisaKodlar = new ConcurrentDictionary<string, OturumBilgisi>();
        private readonly ConcurrentDictionary<string, BekleyenMasaustuTalebi> _masaustuTalepleri = new ConcurrentDictionary<string, BekleyenMasaustuTalebi>();

        public OturumYoneticisi(AyarlarServisi ayarlar)
        {
            _ayarlar = ayarlar ?? throw new ArgumentNullException(nameof(ayarlar));
        }

        public OturumBilgisi GirisYap(KullaniciRolu rol, string parola, string kullaniciAdi, string kaynak)
        {
            if (rol == KullaniciRolu.Musteri)
                throw new UnauthorizedAccessException("Musteri girisi icin Ehliyet No ve kisisel parola gereklidir.");

            if (!GuvenlikYardimcisi.ParolaDogrula(parola, _ayarlar.YoneticiSifreHash))
                throw new UnauthorizedAccessException("Yonetici parolasi hatali.");

            return OturumOlustur(KullaniciRolu.Yonetici, kullaniciAdi, kaynak);
        }

        public OturumBilgisi GirisYapMusteri(Musteri musteri, string kaynak)
        {
            if (musteri == null)
                throw new ArgumentNullException(nameof(musteri));

            return OturumOlustur(
                KullaniciRolu.Musteri,
                musteri.AdSoyad,
                kaynak,
                musteri.MusteriId,
                musteri.AdSoyad,
                musteri.EhliyetNo);
        }

        public OturumBilgisi OturumOlustur(
            KullaniciRolu rol,
            string kullaniciAdi,
            string kaynak,
            int? bagliMusteriId = null,
            string bagliMusteriAd = null,
            string bagliEhliyetNo = null)
        {
            SuresiDolanlariTemizle();

            string token = Guid.NewGuid().ToString("N");
            string kisaKod = KisaKodUret();
            DateTime simdi = DateTime.UtcNow;
            DateTime bitis = simdi.AddMinutes(_ayarlar.OturumSuresiDakika);

            var oturum = new OturumBilgisi(
                token, kisaKod, rol, kullaniciAdi, kaynak, simdi, bitis,
                bagliMusteriId, bagliMusteriAd, bagliEhliyetNo);
            _tokenlar[token] = oturum;
            _kisaKodlar[kisaKod] = oturum;
            return oturum;
        }

        public BekleyenMasaustuTalebi MasaustuGirisTalebiOlustur()
        {
            SuresiDolanlariTemizle();
            string kod = KisaKodUret();
            DateTime simdi = DateTime.UtcNow;
            var talep = new BekleyenMasaustuTalebi(kod, simdi, simdi.AddMinutes(30));
            _masaustuTalepleri[kod] = talep;
            return talep;
        }

        public OturumBilgisi MasaustuTalebiOnayla(
            string kod,
            KullaniciRolu rol,
            string parola,
            string kullaniciAdi,
            OturumBilgisi mevcutMobilOturum = null,
            Musteri dogrulanmisMusteri = null)
        {
            SuresiDolanlariTemizle();

            string temizKod = (kod ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(temizKod) || !_masaustuTalepleri.TryGetValue(temizKod, out BekleyenMasaustuTalebi talep))
                throw new UnauthorizedAccessException("Masaustu giris kodu bulunamadi veya suresi dolmus. PC ekranindaki guncel QR/kodu kullanin.");

            if (talep.SuresiDolduMu)
                throw new UnauthorizedAccessException("Masaustu giris kodunun suresi dolmus.");

            OturumBilgisi oturum;
            if (mevcutMobilOturum != null && !mevcutMobilOturum.SuresiDolduMu)
            {
                oturum = OturumOlustur(
                    mevcutMobilOturum.Rol,
                    mevcutMobilOturum.KullaniciAdi,
                    "MobilOnay",
                    mevcutMobilOturum.BagliMusteriId,
                    mevcutMobilOturum.BagliMusteriAd,
                    mevcutMobilOturum.BagliEhliyetNo);
            }
            else if (rol == KullaniciRolu.Musteri)
            {
                if (dogrulanmisMusteri == null)
                    throw new UnauthorizedAccessException("Musteri onayi icin Ehliyet No ve kisisel parola dogrulamasi zorunludur.");
                oturum = GirisYapMusteri(dogrulanmisMusteri, "MobilOnay");
            }
            else
            {
                oturum = GirisYap(rol, parola, kullaniciAdi, "MobilOnay");
            }

            talep.OnaylananOturum = oturum;
            return oturum;
        }

        public BekleyenMasaustuTalebi MasaustuTalepDurumu(string kod)
        {
            if (string.IsNullOrWhiteSpace(kod)) return null;
            if (_masaustuTalepleri.TryGetValue(kod.Trim(), out BekleyenMasaustuTalebi talep))
                return talep;
            return null;
        }

        public OturumBilgisi KisaKodIleSenkronizeEt(string kisaKod, string kaynak)
        {
            SuresiDolanlariTemizle();

            if (string.IsNullOrWhiteSpace(kisaKod))
                throw new UnauthorizedAccessException("Kisa oturum kodu bos olamaz.");

            string temizKod = kisaKod.Trim();
            if (!_kisaKodlar.TryGetValue(temizKod, out OturumBilgisi kaynakOturum) || kaynakOturum.SuresiDolduMu)
            {
                if (_masaustuTalepleri.TryGetValue(temizKod, out BekleyenMasaustuTalebi talep) && !talep.SuresiDolduMu)
                {
                    if (talep.OnaylananOturum != null && !talep.OnaylananOturum.SuresiDolduMu)
                    {
                        kaynakOturum = talep.OnaylananOturum;
                    }
                    else
                    {
                        throw new UnauthorizedAccessException("Bu kod PC giris onay kodudur. Lutfen ustteki 'PC Girisini Telefondan Onayla' kartini kullanin.");
                    }
                }
                else
                {
                    throw new UnauthorizedAccessException("Kisa oturum kodu gecersiz veya suresi dolmus.");
                }
            }

            string mobilToken = Guid.NewGuid().ToString("N");
            var mobilOturum = new OturumBilgisi(
                mobilToken,
                kaynakOturum.KisaKod,
                kaynakOturum.Rol,
                kaynakOturum.KullaniciAdi,
                string.IsNullOrWhiteSpace(kaynak) ? "MobilWeb" : kaynak,
                DateTime.UtcNow,
                kaynakOturum.BitisZamani,
                kaynakOturum.BagliMusteriId,
                kaynakOturum.BagliMusteriAd,
                kaynakOturum.BagliEhliyetNo);

            _tokenlar[mobilToken] = mobilOturum;
            return mobilOturum;
        }

        public OturumBilgisi TokenDogrula(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            if (_tokenlar.TryGetValue(token.Trim(), out OturumBilgisi oturum))
            {
                if (oturum.SuresiDolduMu)
                {
                    _tokenlar.TryRemove(token.Trim(), out _);
                    return null;
                }
                return oturum;
            }
            return null;
        }

        public void OturumKapat(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return;

            if (_tokenlar.TryRemove(token.Trim(), out OturumBilgisi silinen))
                _kisaKodlar.TryRemove(silinen.KisaKod, out _);
        }

        private void SuresiDolanlariTemizle()
        {
            foreach (var kv in _tokenlar)
            {
                if (kv.Value.SuresiDolduMu)
                    _tokenlar.TryRemove(kv.Key, out _);
            }
            foreach (var kv in _kisaKodlar)
            {
                if (kv.Value.SuresiDolduMu)
                    _kisaKodlar.TryRemove(kv.Key, out _);
            }
            foreach (var kv in _masaustuTalepleri)
            {
                if (kv.Value.SuresiDolduMu)
                    _masaustuTalepleri.TryRemove(kv.Key, out _);
            }
        }

        private static string KisaKodUret()
        {
            byte[] bytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            uint sayi = (BitConverter.ToUInt32(bytes, 0) % 900000U) + 100000U;
            return sayi.ToString();
        }
    }
}
