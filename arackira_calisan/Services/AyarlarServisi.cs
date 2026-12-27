using System;
using System.Configuration;
using System.Globalization;

namespace arackira.Services
{
    /// <summary>
    /// App.config uzerinden veritabani baglanti dizesini, LAN portunu, konum esigini ve parola hashlerini okur.
    /// </summary>
    public sealed class AyarlarServisi
    {
        public string BaglantiDizesi { get; }
        public int LanPort { get; }
        public double MerkezEnlem { get; }
        public double MerkezBoylam { get; }
        public double MaksMesafeMetre { get; }
        public bool KonumKontrolZorunlu { get; }
        public int OturumSuresiDakika { get; }
        public string YoneticiSifreHash { get; }
        public string MusteriSifreHash { get; }

        public AyarlarServisi(
            string baglantiDizesi,
            int lanPort,
            double merkezEnlem,
            double merkezBoylam,
            double maksMesafeMetre,
            bool konumKontrolZorunlu,
            int oturumSuresiDakika,
            string yoneticiSifreHash,
            string musteriSifreHash)
        {
            BaglantiDizesi = baglantiDizesi;
            LanPort = lanPort;
            MerkezEnlem = merkezEnlem;
            MerkezBoylam = merkezBoylam;
            MaksMesafeMetre = maksMesafeMetre <= 0 ? 500.0 : maksMesafeMetre;
            KonumKontrolZorunlu = konumKontrolZorunlu;
            OturumSuresiDakika = oturumSuresiDakika;
            YoneticiSifreHash = yoneticiSifreHash;
            MusteriSifreHash = musteriSifreHash;
        }

        public static AyarlarServisi AppConfigdenYukle()
        {
            string connStr = ConfigurationManager.ConnectionStrings["AracKiraDb"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connStr))
                throw new ConfigurationErrorsException("App.config icinde 'AracKiraDb' baglanti dizesi tanimli degil.");

            int lanPort = IntOku("LanPort", 5080);
            double enlem = DoubleOku("MerkezEnlem", 41.0082);
            double boylam = DoubleOku("MerkezBoylam", 28.9784);
            double maksMesafe = DoubleOku("MaksMesafeMetre", 500.0);
            bool konumZorunlu = BoolOku("KonumKontrolZorunlu", false);
            int oturumDk = IntOku("OturumSuresiDakika", 30);

            string yoneticiHash = ConfigurationManager.AppSettings["YoneticiSifreHash"] ?? string.Empty;
            string musteriHash = ConfigurationManager.AppSettings["MusteriSifreHash"] ?? string.Empty;

            return new AyarlarServisi(
                connStr,
                lanPort,
                enlem,
                boylam,
                maksMesafe,
                konumZorunlu,
                oturumDk,
                yoneticiHash,
                musteriHash);
        }

        private static int IntOku(string key, int varsayilan)
        {
            string val = ConfigurationManager.AppSettings[key];
            return int.TryParse(val, out int sonuc) && sonuc > 0 ? sonuc : varsayilan;
        }

        private static double DoubleOku(string key, double varsayilan)
        {
            string val = ConfigurationManager.AppSettings[key];
            return double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out double sonuc)
                ? sonuc
                : varsayilan;
        }

        private static bool BoolOku(string key, bool varsayilan)
        {
            string val = ConfigurationManager.AppSettings[key];
            return bool.TryParse(val, out bool sonuc) ? sonuc : varsayilan;
        }
    }
}
