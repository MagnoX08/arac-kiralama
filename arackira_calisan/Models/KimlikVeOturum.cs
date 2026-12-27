using System;
using System.Collections.Generic;
using System.Text;

namespace arackira.Models
{
    public enum KullaniciRolu
    {
        Musteri = 1,
        Yonetici = 2
    }

    public sealed class OturumBilgisi
    {
        public string Token { get; }
        public string KisaKod { get; }
        public KullaniciRolu Rol { get; }
        public string KullaniciAdi { get; }
        public string Kaynak { get; }
        public int? BagliMusteriId { get; }
        public string BagliMusteriAd { get; }
        public string BagliEhliyetNo { get; }
        public DateTime OlusturmaZamani { get; }
        public DateTime BitisZamani { get; }

        public bool SuresiDolduMu => DateTime.UtcNow >= BitisZamani;

        public OturumBilgisi(
            string token,
            string kisaKod,
            KullaniciRolu rol,
            string kullaniciAdi,
            string kaynak,
            DateTime olusturmaZamani,
            DateTime bitisZamani,
            int? bagliMusteriId = null,
            string bagliMusteriAd = null,
            string bagliEhliyetNo = null)
        {
            Token = token ?? throw new ArgumentNullException(nameof(token));
            KisaKod = kisaKod ?? throw new ArgumentNullException(nameof(kisaKod));
            Rol = rol;
            KullaniciAdi = string.IsNullOrWhiteSpace(kullaniciAdi) ? rol.ToString() : kullaniciAdi.Trim();
            Kaynak = string.IsNullOrWhiteSpace(kaynak) ? "Masaustu" : kaynak.Trim();
            BagliMusteriId = bagliMusteriId;
            BagliMusteriAd = bagliMusteriAd;
            BagliEhliyetNo = bagliEhliyetNo;
            OlusturmaZamani = olusturmaZamani;
            BitisZamani = bitisZamani;
        }
    }

    public sealed class PlakaAnalizSonucu
    {
        public string HamPlaka { get; }
        public string NormalizePlaka { get; }
        public bool BelirsizlikVarMi => Uyarilar.Count > 0;
        public List<string> Uyarilar { get; }
        public List<string> Oneriler { get; }

        public PlakaAnalizSonucu(string hamPlaka, string normalizePlaka, List<string> uyarilar, List<string> oneriler)
        {
            HamPlaka = hamPlaka ?? string.Empty;
            NormalizePlaka = normalizePlaka ?? string.Empty;
            Uyarilar = uyarilar ?? new List<string>();
            Oneriler = oneriler ?? new List<string>();
        }
    }

    /// <summary>
    /// Plaka metnini normalize eder ve OCR kaynakli 0/O, 1/I, 8/B karisikliklarini tespit eder.
    /// </summary>
    public static class PlakaNormalizer
    {
        public static string Normalize(string hamPlaka)
        {
            if (string.IsNullOrWhiteSpace(hamPlaka))
                return string.Empty;

            var sb = new StringBuilder(hamPlaka.Length);
            foreach (char ch in hamPlaka.Trim())
            {
                char mapped = TurkceHarfDonustur(ch);
                if (char.IsLetterOrDigit(mapped))
                    sb.Append(char.ToUpperInvariant(mapped));
            }
            return sb.ToString();
        }

        public static PlakaAnalizSonucu AnalizEt(string hamPlaka)
        {
            string norm = Normalize(hamPlaka);
            var uyarilar = new List<string>();
            var oneriler = new List<string>();

            if (string.IsNullOrEmpty(norm))
            {
                uyarilar.Add("Plaka bos veya gecersiz.");
                return new PlakaAnalizSonucu(hamPlaka, norm, uyarilar, oneriler);
            }

            bool karisikKarakterVar = false;
            foreach (char c in norm)
            {
                if (c == '0' || c == 'O' || c == '1' || c == 'I' || c == '8' || c == 'B')
                {
                    karisikKarakterVar = true;
                    break;
                }
            }

            if (karisikKarakterVar)
            {
                uyarilar.Add("OCR uyarisi: Plakada 0/O, 1/I veya 8/B karakterleri bulunuyor. Lutfen kameradaki okumayi dogrulayin.");
            }

            // Turkiye plaka formatina gore olasi rakam<->harf duzeltme onerisi uret (ilk 2 ve son 2-4 karakter genelde rakam, orta 1-3 harf)
            if (norm.Length >= 5 && norm.Length <= 9)
            {
                char[] duzeltilmis = norm.ToCharArray();
                bool degisti = false;

                // Ilk 2 karakter il kodu (rakam olmali)
                for (int i = 0; i < 2; i++)
                {
                    char r = HarfiRakamaCevir(duzeltilmis[i]);
                    if (r != duzeltilmis[i]) { duzeltilmis[i] = r; degisti = true; }
                }

                // Son 2 karakter (rakam olmali)
                for (int i = norm.Length - 2; i < norm.Length; i++)
                {
                    char r = HarfiRakamaCevir(duzeltilmis[i]);
                    if (r != duzeltilmis[i]) { duzeltilmis[i] = r; degisti = true; }
                }

                string aday = new string(duzeltilmis);
                if (degisti && aday != norm)
                {
                    uyarilar.Add($"Il/numara bolumunde harf algilandi; '{aday}' olarak duzeltme onerilir.");
                    oneriler.Add(aday);
                }
            }

            return new PlakaAnalizSonucu(hamPlaka, norm, uyarilar, oneriler);
        }

        private static char TurkceHarfDonustur(char c)
        {
            switch (c)
            {
                case 'ç': case 'Ç': return 'C';
                case 'ğ': case 'Ğ': return 'G';
                case 'ı': case 'İ': return 'I';
                case 'ö': case 'Ö': return 'O';
                case 'ş': case 'Ş': return 'S';
                case 'ü': case 'Ü': return 'U';
                default: return c;
            }
        }

        private static char HarfiRakamaCevir(char c)
        {
            switch (c)
            {
                case 'O': return '0';
                case 'I': return '1';
                case 'B': return '8';
                default: return c;
            }
        }
    }
}
