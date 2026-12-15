using System.Data;
using Npgsql;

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
                       COALESCE(SUM(COALESCE(k.gercek_iade_tarihi, k.planlanan_iade_tarihi) - k.alis_tarihi), 0) AS ""Toplam Kiralanan Gun"",
                       COALESCE(SUM(o.toplam_tutar), 0) AS ""Toplam Gelir (TL)""
                FROM araclar a
                LEFT JOIN kiralamalar k ON a.arac_id = k.arac_id
                LEFT JOIN odemeler o ON k.kiralama_id = o.kiralama_id
                GROUP BY a.arac_id, a.plaka, a.tur_kodu, a.marka_model
                ORDER BY ""Toplam Gelir (TL)"" DESC;");
        }

        public DataTable MusteriGecmisiRaporu(int musteriId = 0)
        {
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
                new NpgsqlParameter("@mid", musteriId));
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
                       (CURRENT_DATE - son_bakim_tarihi) AS ""Gecen Gun"",
                       CASE durum_kodu WHEN 3 THEN 'Bakimda' ELSE 'Bakim Gecikti' END AS ""Durum""
                FROM araclar
                WHERE (CURRENT_DATE - son_bakim_tarihi) >= bakim_araligi_gun
                   OR durum_kodu = 3
                ORDER BY ""Gecen Gun"" DESC;");
        }
    }
}
