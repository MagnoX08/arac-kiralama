using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using arackira.Models;

namespace arackira.Data
{
    public class AracDeposu
    {
        private readonly VeriTabani _db;

        public AracDeposu(VeriTabani db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public List<Arac> TumAraclariGetir(int turKodu = 0, bool sadeceMusait = false, DateTime? alis = null, DateTime? iade = null)
        {
            string sql = @"
                SELECT a.arac_id, a.plaka, a.tur_kodu, a.marka_model, a.yil,
                       a.kapasite_degeri, a.gunluk_fiyat, a.durum_kodu,
                       a.son_bakim_tarihi, a.bakim_araligi_gun
                FROM araclar a
                WHERE (@turKodu = 0 OR a.tur_kodu = @turKodu)
                  AND (@sadeceMusait = FALSE OR a.durum_kodu = 1)
                  AND (@tarihKontrol = FALSE OR NOT EXISTS (
                        SELECT 1 FROM kiralamalar k
                        WHERE k.arac_id = a.arac_id
                          AND k.durum = 'Aktif'
                          AND k.alis_tarihi <= @iadeTarihi
                          AND k.planlanan_iade_tarihi >= @alisTarihi
                  ))
                ORDER BY a.arac_id;";

            bool tarihKontrol = alis.HasValue && iade.HasValue;
            DataTable dt = _db.ExecuteQuery(
                sql,
                new NpgsqlParameter("@turKodu", turKodu),
                new NpgsqlParameter("@sadeceMusait", sadeceMusait),
                new NpgsqlParameter("@tarihKontrol", tarihKontrol),
                new NpgsqlParameter("@alisTarihi", tarihKontrol ? alis.Value.Date : DateTime.Today),
                new NpgsqlParameter("@iadeTarihi", tarihKontrol ? iade.Value.Date : DateTime.Today));

            var liste = new List<Arac>();
            foreach (DataRow row in dt.Rows)
            {
                liste.Add(SatirdanAracOlustur(row));
            }
            return liste;
        }

        public DataTable AracTablosuGetir(int turKodu = 0, bool sadeceMusait = false)
        {
            string sql = @"
                SELECT arac_id AS ""ID"",
                       plaka AS ""Plaka"",
                       CASE tur_kodu WHEN 1 THEN 'Otomobil' WHEN 2 THEN 'Minibus' ELSE 'Kamyonet' END AS ""Tur"",
                       marka_model AS ""Marka Model"",
                       yil AS ""Yil"",
                       kapasite_degeri AS ""Kapasite"",
                       gunluk_fiyat AS ""Baz Gunluk Fiyat"",
                       CASE durum_kodu WHEN 1 THEN 'Musait' WHEN 2 THEN 'Kirada' ELSE 'Bakimda' END AS ""Durum"",
                       son_bakim_tarihi AS ""Son Bakim"",
                       bakim_araligi_gun AS ""Bakim Araligi (Gun)""
                FROM araclar
                WHERE (@turKodu = 0 OR tur_kodu = @turKodu)
                  AND (@sadeceMusait = FALSE OR durum_kodu = 1)
                ORDER BY arac_id;";

            return _db.ExecuteQuery(
                sql,
                new NpgsqlParameter("@turKodu", turKodu),
                new NpgsqlParameter("@sadeceMusait", sadeceMusait));
        }

        public void AracEkle(Arac arac)
        {
            string sql = @"
                INSERT INTO araclar (plaka, tur_kodu, marka_model, yil, kapasite_degeri, gunluk_fiyat, durum_kodu, son_bakim_tarihi, bakim_araligi_gun)
                VALUES (@plaka, @tur, @marka, @yil, @kapasite, @fiyat, @durum, @bakim, @aralik);";

            _db.ExecuteNonQuery(
                sql,
                new NpgsqlParameter("@plaka", arac.Plaka),
                new NpgsqlParameter("@tur", arac.TurKodu),
                new NpgsqlParameter("@marka", arac.MarkaModel),
                new NpgsqlParameter("@yil", arac.Yil),
                new NpgsqlParameter("@kapasite", arac.KapasiteDegeri),
                new NpgsqlParameter("@fiyat", arac.GunlukFiyat),
                new NpgsqlParameter("@durum", arac.DurumKodu),
                new NpgsqlParameter("@bakim", arac.SonBakimTarihi),
                new NpgsqlParameter("@aralik", arac.BakimAraligiGun));
        }

        public void AracGuncelle(Arac arac)
        {
            string sql = @"
                UPDATE araclar
                SET plaka = @plaka,
                    tur_kodu = @tur,
                    marka_model = @marka,
                    yil = @yil,
                    kapasite_degeri = @kapasite,
                    gunluk_fiyat = @fiyat,
                    son_bakim_tarihi = @bakim,
                    bakim_araligi_gun = @aralik
                WHERE arac_id = @id;";

            _db.ExecuteNonQuery(
                sql,
                new NpgsqlParameter("@id", arac.AracId),
                new NpgsqlParameter("@plaka", arac.Plaka),
                new NpgsqlParameter("@tur", arac.TurKodu),
                new NpgsqlParameter("@marka", arac.MarkaModel),
                new NpgsqlParameter("@yil", arac.Yil),
                new NpgsqlParameter("@kapasite", arac.KapasiteDegeri),
                new NpgsqlParameter("@fiyat", arac.GunlukFiyat),
                new NpgsqlParameter("@bakim", arac.SonBakimTarihi),
                new NpgsqlParameter("@aralik", arac.BakimAraligiGun));
        }

        public void AracSil(int aracId)
        {
            _db.ExecuteNonQuery(
                "DELETE FROM araclar WHERE arac_id = @id AND durum_kodu = 1;",
                new NpgsqlParameter("@id", aracId));
        }

        public void BakimaGonder(int aracId, string aciklama, decimal maliyet)
        {
            _db.ExecuteNonQuery(
                "INSERT INTO bakimlar (arac_id, bakim_tarihi, aciklama, maliyet) VALUES (@id, CURRENT_DATE, @aciklama, @maliyet);",
                new NpgsqlParameter("@id", aracId),
                new NpgsqlParameter("@aciklama", aciklama),
                new NpgsqlParameter("@maliyet", maliyet));

            _db.ExecuteNonQuery(
                "UPDATE araclar SET durum_kodu = 3 WHERE arac_id = @id;",
                new NpgsqlParameter("@id", aracId));
        }

        public void BakimdanCikar(int aracId)
        {
            _db.ExecuteNonQuery(
                "UPDATE araclar SET durum_kodu = 1, son_bakim_tarihi = CURRENT_DATE WHERE arac_id = @id;",
                new NpgsqlParameter("@id", aracId));
        }

        public static Arac SatirdanAracOlustur(DataRow row)
        {
            int id = Convert.ToInt32(row["arac_id"]);
            string plaka = row["plaka"].ToString();
            int tur = Convert.ToInt32(row["tur_kodu"]);
            string marka = row["marka_model"].ToString();
            int yil = Convert.ToInt32(row["yil"]);
            decimal kapasite = Convert.ToDecimal(row["kapasite_degeri"]);
            decimal fiyat = Convert.ToDecimal(row["gunluk_fiyat"]);
            int durum = Convert.ToInt32(row["durum_kodu"]);
            DateTime sonBakim = Convert.ToDateTime(row["son_bakim_tarihi"]);
            int aralik = Convert.ToInt32(row["bakim_araligi_gun"]);

            Arac arac;
            switch (tur)
            {
                case 1:
                    arac = new Otomobil(plaka, marka, yil, kapasite, fiyat, sonBakim);
                    break;
                case 2:
                    arac = new Minibus(plaka, marka, yil, Convert.ToInt32(kapasite), fiyat, sonBakim);
                    break;
                case 3:
                    arac = new Kamyonet(plaka, marka, yil, kapasite, fiyat, sonBakim);
                    break;
                default:
                    throw new InvalidOperationException("Bilinmeyen arac tur kodu: " + tur);
            }

            arac.AracId = id;
            arac.DurumKodu = durum;
            arac.BakimAraligiGun = aralik;
            return arac;
        }
    }
}
