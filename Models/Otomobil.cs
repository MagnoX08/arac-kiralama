using System;

namespace arackira.Models
{
    public class Otomobil : Arac
    {
        public int KapiSayisi { get; set; }

        public Otomobil(
            int id,
            string plaka,
            string markaModel,
            Para gunlukUcret,
            int durumKodu,
            int kapiSayisi = 4)
            : base(id, plaka, markaModel, gunlukUcret, turKodu: 1, durumKodu: durumKodu)
        {
            if (kapiSayisi < 2 || kapiSayisi > 5)
                throw new ArgumentOutOfRangeException(nameof(kapiSayisi), "Otomobil kapı sayısı 2 ile 5 arasında olmalıdır.");

            KapiSayisi = kapiSayisi;
        }

        public override string TurAdi => "Otomobil";
    }
}
