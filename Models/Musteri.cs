using System;

namespace arackira.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string EhliyetNo { get; set; }

        public Musteri(int id, string adSoyad, string telefon, string ehliyetNo)
        {
            if (string.IsNullOrWhiteSpace(adSoyad))
                throw new ArgumentException("Müşteri adı soyadı boş olamaz.", nameof(adSoyad));

            if (string.IsNullOrWhiteSpace(telefon))
                throw new ArgumentException("Telefon numarası boş olamaz.", nameof(telefon));

            if (string.IsNullOrWhiteSpace(ehliyetNo))
                throw new ArgumentException("Ehliyet numarası boş olamaz.", nameof(ehliyetNo));

            Id = id;
            AdSoyad = adSoyad.Trim();
            Telefon = telefon.Trim();
            EhliyetNo = ehliyetNo.Trim().ToUpperInvariant();
        }

        public override string ToString()
        {
            return $"{AdSoyad} ({Telefon})";
        }
    }
}