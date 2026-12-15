using System;
using arackira.Models;

namespace arackira.Tests
{
    public static class OopDogrulamaTestleri
    {
        public static void TumBirimKontrolleriniCalistir()
        {
            Arac oto = new Otomobil("34TEST01", "Corolla", 2023, 1.1m, 1000m, DateTime.Today);
            Arac minibus = new Minibus("34TEST02", "Sprinter", 2022, 16, 2000m, DateTime.Today);
            Arac kamyonet = new Kamyonet("34TEST03", "Daily", 2023, 3500m, 2000m, DateTime.Today);

            if (oto.UcretHesapla(7) != 6930m) throw new Exception("Otomobil 7 gun indirim testi basarisiz.");
            if (minibus.GunlukTemelUcret() != 2210m) throw new Exception("Minibus koltuk farki testi basarisiz.");
            if (kamyonet.GunlukTemelUcret() != 2360m) throw new Exception("Kamyonet tonaj farki testi basarisiz.");

            Sure s1 = new Sure(3);
            Sure s2 = new Sure(4);
            if ((s1 + s2).Gun != 7 || !(s2 > s1)) throw new Exception("Sure operator testi basarisiz.");

            Para p1 = new Para(1500m);
            Para p2 = new Para(350m);
            if ((p1 + p2).Tutar != 1850m || (p1 * 2m).Tutar != 3000m) throw new Exception("Para operator testi basarisiz.");

            var m1 = new Musteri("Ali Veli", "EH9999");
            var m2 = new Musteri("Ayse Yilmaz", "EH8888", DateTime.Today.AddYears(2), "05320000000", "Istanbul");
            if (!m1.EhliyetGecerliMi(DateTime.Today) || !m2.EhliyetGecerliMi(DateTime.Today))
                throw new Exception("Musteri kurucu testi basarisiz.");
        }
    }
}
