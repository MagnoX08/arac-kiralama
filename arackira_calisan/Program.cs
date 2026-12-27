using System;
using System.Windows.Forms;
using arackira.Data;
using arackira.Forms;
using arackira.Services;
using arackira.Tests;

namespace arackira_calisan
{
    internal static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (args != null && args.Length > 0 && string.Equals(args[0], "--test", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    int gecenTestSayisi = OopDogrulamaTestleri.TumBirimKontrolleriniCalistir();
                    Console.WriteLine($"BASARILI: {gecenTestSayisi} birim dogrulama testi gecti.");
                    return 0;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine("TEST HATASI: " + ex);
                    return 1;
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AyarlarServisi ayarlar = AyarlarServisi.AppConfigdenYukle();
            var db = new VeriTabani(ayarlar.BaglantiDizesi);
            try
            {
                db.ExecuteScalar("SELECT 1;");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "SQL Server veritabanına bağlanılamadı.\n\n" +
                    "Lütfen SQL Server servisinin çalıştığından ve App.config içindeki 'AracKiraDb' bağlantı dizesinin doğru olduğundan emin olun.\n\n" +
                    "Detay: " + ex.Message,
                    "Veritabanı Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return 1;
            }

            var oturumYoneticisi = new OturumYoneticisi(ayarlar);
            var aracDeposu = new AracDeposu(db);
            var musteriDeposu = new MusteriDeposu(db);
            var kiralamaDeposu = new KiralamaDeposu(db);
            var raporDeposu = new RaporDeposu(db);
            var yakinlik = new YakinlikKontrolu(ayarlar);
            var plakaServisi = new PlakaAksiyonServisi(db, aracDeposu, musteriDeposu, kiralamaDeposu);

            using (var webSunucusu = new YerelWebSunucusu(
                ayarlar,
                oturumYoneticisi,
                yakinlik,
                aracDeposu,
                musteriDeposu,
                kiralamaDeposu,
                raporDeposu,
                plakaServisi))
            {
                webSunucusu.Baslat();
                if (!webSunucusu.Calisiyor || webSunucusu.FallbackModu)
                {
                    Console.Error.WriteLine("LAN Web Sunucusu Uyarisi: " + webSunucusu.SonHata);
                }

                using (var giris = new GirisForm(oturumYoneticisi, ayarlar, webSunucusu, musteriDeposu))
                {
                    if (giris.ShowDialog() != DialogResult.OK || giris.AcilanOturum == null)
                        return 0;

                    Application.Run(new AnaForm(db, ayarlar, oturumYoneticisi, giris.AcilanOturum, webSunucusu));
                }
            }

            return 0;
        }
    }
}
