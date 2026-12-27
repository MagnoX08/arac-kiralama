using System;
using System.Data;
using System.Data.SqlClient;
using arackira.Models;
using arackira.Services;

namespace arackira.Data
{
    public class RaporDeposu
    {
        private readonly VeriTabani _db;

        public RaporDeposu(VeriTabani db)
        {
            _db = db;
        }

        public DataTable AracDolulukVeGelirRaporu()
        {
            return _db.ExecuteQuery(@"
                SELECT a.plaka AS ""Plaka"",
                       CASE a.tur_kodu WHEN 1 THEN 'Otomobil' WHEN 2 THEN 'Minibus' ELSE 'Kamyonet' END AS ""Tur"",
                       a.marka_model AS ""Marka Model"",
                       COUNT(k.kiralama_id) AS ""Kiralama Sayisi"",
                       COALESCE(SUM(DATEDIFF(day, k.alis_tarihi, COALESCE(k.gercek_iade_tarihi, k.planlanan_iade_tarihi))), 0) AS ""Toplam Kiralanan Gun"",
                       COALESCE(SUM(o.toplam_tutar), 0) AS ""Toplam Gelir (TL)""
                FROM araclar a
                LEFT JOIN kiralamalar k ON a.arac_id = k.arac_id
                LEFT JOIN odemeler o ON k.kiralama_id = o.kiralama_id
                GROUP BY a.arac_id, a.plaka, a.tur_kodu, a.marka_model
                ORDER BY ""Toplam Gelir (TL)"" DESC;");
        }

        public DataTable MusteriGecmisiRaporu(int musteriId = 0, OturumBilgisi oturum = null)
        {
            OturumBilgisi etkin = oturum ?? OturumBaglami.AktifMasaustuOturumu;
            if (etkin != null && etkin.Rol == KullaniciRolu.Musteri && etkin.BagliMusteriId.HasValue)
                musteriId = etkin.BagliMusteriId.Value;

            return _db.ExecuteQuery(@"
                SELECT m.ad_soyad AS ""Musteri"",
                       m.ehliyet_no AS ""Ehliyet No"",
                       a.plaka AS ""Plaka"",
                       a.marka_model AS ""Arac"",
                       k.alis_tarihi AS ""Alis"",
                       k.planlanan_iade_tarihi AS ""Planlanan Iade"",
                       k.gercek_iade_tarihi AS ""Gercek Iade"",
                       k.durum AS ""Durum"",
                       COALESCE(o.toplam_tutar, 0) AS ""Toplam Tutar (TL)""
                FROM kiralamalar k
                JOIN musteriler m ON k.musteri_id = m.musteri_id
                JOIN araclar a ON k.arac_id = a.arac_id
                LEFT JOIN odemeler o ON k.kiralama_id = o.kiralama_id
                WHERE (@mid = 0 OR m.musteri_id = @mid)
                ORDER BY k.alis_tarihi DESC;",
                new SqlParameter("@mid", musteriId));
        }

        public DataTable BakimZamaniGelenAraclar()
        {
            return _db.ExecuteQuery(@"
                SELECT arac_id AS ""ID"",
                       plaka AS ""Plaka"",
                       CASE tur_kodu WHEN 1 THEN 'Otomobil' WHEN 2 THEN 'Minibus' ELSE 'Kamyonet' END AS ""Tur"",
                       marka_model AS ""Marka Model"",
                       son_bakim_tarihi AS ""Son Bakim"",
                       bakim_araligi_gun AS ""Periyot (Gun)"",
                       DATEDIFF(day, son_bakim_tarihi, CAST(GETDATE() AS date)) AS ""Gecen Gun"",
                       CASE durum_kodu WHEN 3 THEN 'Bakimda' ELSE 'Bakim Gecikti' END AS ""Durum""
                FROM araclar
                WHERE DATEDIFF(day, son_bakim_tarihi, CAST(GETDATE() AS date)) >= bakim_araligi_gun
                   OR durum_kodu = 3
                ORDER BY ""Gecen Gun"" DESC;");
        }

        public DataTable IslemLoglariGetir(int limit = 100)
        {
            limit = Math.Max(1, limit);
            return _db.ExecuteQuery(@"
                SELECT TOP (@lim)
                       log_id AS ""ID"",
                       kaynak_adi AS ""Kaynak"",
                       islem_tipi AS ""Islem"",
                       detay AS ""Detay"",
                       tarih AS ""Zaman""
                FROM islem_loglari
                ORDER BY log_id DESC;",
                new SqlParameter("@lim", limit));
        }
    }
}
