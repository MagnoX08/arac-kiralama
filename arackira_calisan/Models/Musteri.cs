using System;

namespace arackira.Models
{
    public class Musteri
    {
        public int MusteriId { get; set; }
        public string AdSoyad { get; set; }
        public string EhliyetNo { get; set; }
        public DateTime EhliyetGecerlilik { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }

        public Musteri(string adSoyad, string ehliyetNo)
            : this(adSoyad, ehliyetNo, DateTime.Today.AddYears(2), "05000000000", "Belirtilmedi")
        {
        }

        public Musteri(string adSoyad, string ehliyetNo, string telefon, string adres)
            : this(adSoyad, ehliyetNo, DateTime.Today.AddYears(2), telefon, adres)
        {
        }

        public Musteri(string adSoyad, string ehliyetNo, DateTime ehliyetGecerlilik, string telefon, string adres)
        {
            if (string.IsNullOrWhiteSpace(adSoyad) || adSoyad.Trim().Length < 3)
                throw new ArgumentException("Musteri ad soyad en az 3 karakter olmalidir.", nameof(adSoyad));
            if (string.IsNullOrWhiteSpace(ehliyetNo) || ehliyetNo.Trim().Length < 4)
                throw new ArgumentException("Gecerli bir ehliyet numarasi giriniz.", nameof(ehliyetNo));
            if (string.IsNullOrWhiteSpace(telefon))
                throw new ArgumentException("Telefon numarasi bos olamaz.", nameof(telefon));

            AdSoyad = adSoyad.Trim();
            EhliyetNo = ehliyetNo.Trim().ToUpperInvariant();
            EhliyetGecerlilik = ehliyetGecerlilik.Date;
            Telefon = telefon.Trim();
            Adres = string.IsNullOrWhiteSpace(adres) ? "Belirtilmedi" : adres.Trim();
        }

        public bool EhliyetGecerliMi(DateTime kontrolTarihi)
        {
            return EhliyetGecerlilik.Date >= kontrolTarihi.Date;
        }

        public override string ToString()
        {
            return $"{AdSoyad} ({EhliyetNo})";
        }
    }
}
