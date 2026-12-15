using System;

namespace arackira.Models
{
    public abstract class Arac
    {
        public int AracId { get; set; }
        public string Plaka { get; }
        public int TurKodu { get; protected set; }
        public string MarkaModel { get; }
        public int Yil { get; }
        public decimal KapasiteDegeri { get; }
        public decimal GunlukFiyat { get; }
        public int DurumKodu { get; set; } // 1:Musait, 2:Kirada, 3:Bakimda
        public DateTime SonBakimTarihi { get; set; }
        public int BakimAraligiGun { get; set; }

        protected Arac(
            string plaka,
            string markaModel,
            int yil,
            decimal kapasiteDegeri,
            decimal gunlukFiyat,
            DateTime sonBakimTarihi,
            int bakimAraligiGun = 180)
        {
            if (string.IsNullOrWhiteSpace(plaka))
                throw new ArgumentException("Plaka bos olamaz.", nameof(plaka));
            if (string.IsNullOrWhiteSpace(markaModel))
                throw new ArgumentException("Marka/model bos olamaz.", nameof(markaModel));
            if (yil < 1995 || yil > DateTime.Now.Year + 1)
                throw new ArgumentException("Gecersiz arac yili.", nameof(yil));
            if (gunlukFiyat <= 0)
                throw new ArgumentException("Gunluk fiyat sifirdan buyuk olmalidir.", nameof(gunlukFiyat));

            Plaka = plaka.Trim().ToUpperInvariant();
            MarkaModel = markaModel.Trim();
            Yil = yil;
            KapasiteDegeri = kapasiteDegeri;
            GunlukFiyat = gunlukFiyat;
            DurumKodu = 1;
            SonBakimTarihi = sonBakimTarihi.Date;
            BakimAraligiGun = bakimAraligiGun > 0 ? bakimAraligiGun : 180;
        }

        public virtual decimal GunlukTemelUcret()
        {
            return GunlukFiyat;
        }

        public virtual decimal UcretHesapla(int gun)
        {
            if (gun <= 0)
                throw new ArgumentException("Kiralama suresi en az 1 gun olmalidir.", nameof(gun));
            return GunlukTemelUcret() * gun;
        }

        public bool BakimZamaniGeldiMi(DateTime referansTarih)
        {
            return (referansTarih.Date - SonBakimTarihi.Date).TotalDays >= BakimAraligiGun;
        }

        public abstract string TurAdi();

        public override string ToString()
        {
            return $"{Plaka} - {MarkaModel} ({TurAdi()}) | Gunluk: {GunlukTemelUcret():N2} TL";
        }
    }

    public sealed class Otomobil : Arac
    {
        public Otomobil(string plaka, string markaModel, int yil, decimal segmentKatsayisi, decimal gunlukFiyat, DateTime sonBakimTarihi)
            : base(plaka, markaModel, yil, segmentKatsayisi, gunlukFiyat, sonBakimTarihi, 180)
        {
            if (segmentKatsayisi < 0.8m || segmentKatsayisi > 2.5m)
                throw new ArgumentException("Otomobil segment katsayisi 0.8 - 2.5 araliginda olmalidir.", nameof(segmentKatsayisi));
            TurKodu = 1;
        }

        public override decimal GunlukTemelUcret()
        {
            return Math.Round(GunlukFiyat * KapasiteDegeri, 2);
        }

        public override decimal UcretHesapla(int gun)
        {
            if (gun <= 0)
                throw new ArgumentException("Kiralama suresi en az 1 gun olmalidir.", nameof(gun));
            decimal tutar = GunlukTemelUcret() * gun;
            return gun >= 7 ? Math.Round(tutar * 0.90m, 2) : Math.Round(tutar, 2);
        }

        public override string TurAdi() => "Otomobil";
    }

    public sealed class Minibus : Arac
    {
        public Minibus(string plaka, string markaModel, int yil, int yolcuKapasitesi, decimal gunlukFiyat, DateTime sonBakimTarihi)
            : base(plaka, markaModel, yil, yolcuKapasitesi, gunlukFiyat, sonBakimTarihi, 150)
        {
            if (yolcuKapasitesi < 5 || yolcuKapasitesi > 25)
                throw new ArgumentException("Minibus yolcu kapasitesi 5 - 25 araliginda olmalidir.", nameof(yolcuKapasitesi));
            TurKodu = 2;
        }

        public override decimal GunlukTemelUcret()
        {
            decimal koltukFarki = KapasiteDegeri > 10 ? (KapasiteDegeri - 10m) * 35m : 0m;
            return Math.Round(GunlukFiyat + koltukFarki, 2);
        }

        public override decimal UcretHesapla(int gun)
        {
            if (gun <= 0)
                throw new ArgumentException("Kiralama suresi en az 1 gun olmalidir.", nameof(gun));
            return Math.Round(GunlukTemelUcret() * gun, 2);
        }

        public override string TurAdi() => "Minibus";
    }

    public sealed class Kamyonet : Arac
    {
        public Kamyonet(string plaka, string markaModel, int yil, decimal yukKapasitesiKg, decimal gunlukFiyat, DateTime sonBakimTarihi)
            : base(plaka, markaModel, yil, yukKapasitesiKg, gunlukFiyat, sonBakimTarihi, 120)
        {
            if (yukKapasitesiKg < 500m || yukKapasitesiKg > 7500m)
                throw new ArgumentException("Kamyonet yuk kapasitesi 500 - 7500 kg araliginda olmalidir.", nameof(yukKapasitesiKg));
            TurKodu = 3;
        }

        public override decimal GunlukTemelUcret()
        {
            decimal tonaj = KapasiteDegeri / 1000m;
            decimal tonajFarki = tonaj > 1.5m ? (tonaj - 1.5m) * 180m : 0m;
            return Math.Round(GunlukFiyat + tonajFarki, 2);
        }

        public override decimal UcretHesapla(int gun)
        {
            if (gun <= 0)
                throw new ArgumentException("Kiralama suresi en az 1 gun olmalidir.", nameof(gun));
            return Math.Round(GunlukTemelUcret() * gun, 2);
        }

        public override string TurAdi() => "Kamyonet";
    }
}
