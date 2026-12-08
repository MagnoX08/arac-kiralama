using System;

namespace arackira.Models
{
    public class Minibus : Arac
    {
        public int KoltukSayisi { get; set; }

        public Minibus(
            int id,
            string plaka,
            string markaModel,
            Para gunlukUcret,
            int durumKodu,
            int koltukSayisi = 14)
            : base(id, plaka, markaModel, gunlukUcret, turKodu: 2, durumKodu: durumKodu)
        {
            if (koltukSayisi < 6 || koltukSayisi > 35)
                throw new ArgumentOutOfRangeException(nameof(koltukSayisi), "Minibüs koltuk sayısı 6 ile 35 arasında olmalıdır.");

            KoltukSayisi = koltukSayisi;
        }

        public override string TurAdi => "Minibus";
    }
}