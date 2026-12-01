using System;

namespace arackira.Models
{
    public class Kamyonet : Arac
    {
        public double MaksimumYukKg { get; set; }

        public Kamyonet(
            int id,
            string plaka,
            string markaModel,
            Para gunlukUcret,
            int durumKodu,
            double maksimumYukKg = 1500.0)
            : base(id, plaka, markaModel, gunlukUcret, turKodu: 3, durumKodu: durumKodu)
        {
            if (maksimumYukKg <= 0 || maksimumYukKg > 7500.0)
                throw new ArgumentOutOfRangeException(nameof(maksimumYukKg), "Maksimum yük kapasitesi 0 ile 7500 kg arasında olmalıdır.");

            MaksimumYukKg = maksimumYukKg;
        }

        public override string TurAdi => "Kamyonet";
    }
}