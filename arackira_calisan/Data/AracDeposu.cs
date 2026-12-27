using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using arackira.Models;
using arackira.Services;

namespace arackira.Data
{
    public class AracDeposu
    {
        private readonly VeriTabani _db;

        public AracDeposu(VeriTabani db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        private static void YoneticiYetkisiKontrolEt(OturumBilgisi oturum, string islem)
        {
            OturumBilgisi etkin = oturum ?? OturumBaglami.AktifMasaustuOturumu;
            if (etkin != null)
                YetkiKontrolu.YoneticiZorunlu(etkin, islem);
        }

        public Arac PlakayaGoreGetir(string plaka)
        {
            string norm = PlakaNormalizer.Normalize(plaka);
            if (string.IsNullOrEmpty(norm))
                return null;

            DataTable dt = _db.ExecuteQuery(@"
                SELECT TOP (1)
                       arac_id, plaka, tur_kodu, marka_model, yil,
                       kapasite_degeri, gunluk_fiyat, durum_kodu,
                       son_bakim_tarihi, bakim_araligi_gun
                FROM araclar
                WHERE UPPER(REPLACE(REPLACE(REPLACE(plaka, ' ', ''), '-', ''), '.', '')) = @plaka;",
                new SqlParameter("@plaka", norm));

            if (dt.Rows.Count == 0)
                return null;

            return SatirdanAracOlustur(dt.Rows[0]);
        }

        public List<Arac> TumAraclariGetir(int turKodu = 0, bool sadeceMusait = false, DateTime? alis = null, DateTime? iade = null)
        {
            string sql = @"
                SELECT a.arac_id, a.plaka, a.tur_kodu, a.marka_model, a.yil,
                       a.kapasite_degeri, a.gunluk_fiyat, a.durum_kodu,
                       a.son_bakim_tarihi, a.bakim_araligi_gun
                FROM araclar a
                WHERE (@turKodu = 0 OR a.tur_kodu = @turKodu)
                  AND (@sadeceMusait = 0 OR a.durum_kodu = 1)
                  AND (@tarihKontrol = 0 OR NOT EXISTS (
                        SELECT 1 FROM kiralamalar k
                        WHERE k.arac_id = a.arac_id
                          AND k.durum = N'Aktif'
                          AND k.alis_tarihi <= @iadeTarihi
                          AND k.planlanan_iade_tarihi >= @alisTarihi
                  ))
                ORDER BY a.arac_id;";

            bool tarihKontrol = alis.HasValue && iade.HasValue;
            DataTable dt = _db.ExecuteQuery(
                sql,
                new SqlParameter("@turKodu", turKodu),
                new SqlParameter("@sadeceMusait", sadeceMusait),
                new SqlParameter("@tarihKontrol", tarihKontrol),
                new SqlParameter("@alisTarihi", tarihKontrol ? alis.Value.Date : DateTime.Today),
                new SqlParameter("@iadeTarihi", tarihKontrol ? iade.Value.Date : DateTime.Today));

            var liste = new List<Arac>();
            foreach (DataRow row in dt.Rows)
            {
                liste.Add(SatirdanAracOlustur(row));
            }
            return liste;
        }

        public DataTable AracTablosuGetir(int turKodu = 0, bool sadeceMusait = false, string aramaMetni = null, DateTime? alis = null, DateTime? iade = null)
        {
            string sql = @"
                SELECT a.arac_id AS ""ID"",
                       a.plaka AS ""Plaka"",
                       CASE a.tur_kodu WHEN 1 THEN 'Otomobil' WHEN 2 THEN 'Minibus' ELSE 'Kamyonet' END AS ""Tur"",
                       a.marka_model AS ""Marka Model"",
                       a.yil AS ""Yil"",
                       a.kapasite_degeri AS ""Kapasite"",
                       CASE a.tur_kodu
                           WHEN 1 THEN CONCAT(CAST(a.kapasite_degeri AS varchar(20)), ' Motor (L)')
                           WHEN 2 THEN CONCAT(CAST(CAST(a.kapasite_degeri AS int) AS varchar(20)), ' Koltuk')
                           ELSE CONCAT(CAST(CAST(a.kapasite_degeri AS int) AS varchar(20)), ' kg')
                       END AS ""Kapasite Detay"",
                       a.gunluk_fiyat AS ""Baz Gunluk Fiyat"",
                       CASE a.durum_kodu WHEN 1 THEN 'Musait' WHEN 2 THEN 'Kirada' ELSE 'Bakimda' END AS ""Durum"",
                       a.son_bakim_tarihi AS ""Son Bakim"",
                       a.bakim_araligi_gun AS ""Bakim Araligi (Gun)"",
                       CAST(CASE WHEN DATEDIFF(day, a.son_bakim_tarihi, CAST(GETDATE() AS date)) >= a.bakim_araligi_gun THEN 1 ELSE 0 END AS bit) AS ""Bakim Gecikti""
                FROM araclar a
                WHERE (@turKodu = 0 OR a.tur_kodu = @turKodu)
                  AND (@sadeceMusait = 0 OR a.durum_kodu = 1)
                  AND (@arama = N'' OR UPPER(a.plaka) LIKE @aramaLike OR UPPER(a.marka_model) LIKE @aramaLike)
                  AND (@tarihKontrol = 0 OR NOT EXISTS (
                        SELECT 1 FROM kiralamalar k
                        WHERE k.arac_id = a.arac_id
                          AND k.durum = N'Aktif'
                          AND k.alis_tarihi <= @iadeTarihi
                          AND k.planlanan_iade_tarihi >= @alisTarihi
                  ))
                ORDER BY a.arac_id;";

            string temizArama = string.IsNullOrWhiteSpace(aramaMetni) ? string.Empty : aramaMetni.Trim().ToUpperInvariant();
            bool tarihKontrol = alis.HasValue && iade.HasValue;

            return _db.ExecuteQuery(
                sql,
                new SqlParameter("@turKodu", turKodu),
                new SqlParameter("@sadeceMusait", sadeceMusait),
                new SqlParameter("@arama", temizArama),
                new SqlParameter("@aramaLike", "%" + temizArama + "%"),
                new SqlParameter("@tarihKontrol", tarihKontrol),
                new SqlParameter("@alisTarihi", tarihKontrol ? alis.Value.Date : DateTime.Today),
                new SqlParameter("@iadeTarihi", tarihKontrol ? iade.Value.Date : DateTime.Today));
        }

        public void AracEkle(Arac arac, OturumBilgisi oturum = null)
        {
            YoneticiYetkisiKontrolEt(oturum, "Arac ekleme");
            string sql = @"
                INSERT INTO araclar (plaka, tur_kodu, marka_model, yil, kapasite_degeri, gunluk_fiyat, durum_kodu, son_bakim_tarihi, bakim_araligi_gun)
                VALUES (@plaka, @tur, @marka, @yil, @kapasite, @fiyat, @durum, @bakim, @aralik);";

            _db.ExecuteNonQuery(
                sql,
                new SqlParameter("@plaka", arac.Plaka),
                new SqlParameter("@tur", arac.TurKodu),
                new SqlParameter("@marka", arac.MarkaModel),
                new SqlParameter("@yil", arac.Yil),
                new SqlParameter("@kapasite", arac.KapasiteDegeri),
                new SqlParameter("@fiyat", arac.GunlukFiyat),
                new SqlParameter("@durum", arac.DurumKodu),
                new SqlParameter("@bakim", arac.SonBakimTarihi),
                new SqlParameter("@aralik", arac.BakimAraligiGun));

            _db.LogYaz("Masaustu", "ARAC_EKLE", $"Plaka={arac.Plaka} | {arac.MarkaModel} | Durum=1");
        }

        public void AracGuncelle(Arac arac, OturumBilgisi oturum = null)
        {
            YoneticiYetkisiKontrolEt(oturum, "Arac guncelleme");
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
                new SqlParameter("@id", arac.AracId),
                new SqlParameter("@plaka", arac.Plaka),
                new SqlParameter("@tur", arac.TurKodu),
                new SqlParameter("@marka", arac.MarkaModel),
                new SqlParameter("@yil", arac.Yil),
                new SqlParameter("@kapasite", arac.KapasiteDegeri),
                new SqlParameter("@fiyat", arac.GunlukFiyat),
                new SqlParameter("@bakim", arac.SonBakimTarihi),
                new SqlParameter("@aralik", arac.BakimAraligiGun));

            _db.LogYaz("Masaustu", "ARAC_GUNCELLE", $"AracId={arac.AracId} | Plaka={arac.Plaka}");
        }

        public void AracSil(int aracId, OturumBilgisi oturum = null)
        {
            YoneticiYetkisiKontrolEt(oturum, "Arac silme");
            int silinen = _db.ExecuteNonQuery(
                "DELETE FROM araclar WHERE arac_id = @id AND durum_kodu = 1;",
                new SqlParameter("@id", aracId));
            if (silinen == 0)
                throw new InvalidOperationException("Sadece musait durumdaki (kirada/bakimda olmayan) araclar silinebilir.");

            _db.LogYaz("Masaustu", "ARAC_SIL", $"AracId={aracId} silindi.");
        }

        public void BakimaGonder(int aracId, string aciklama, decimal maliyet, OturumBilgisi oturum = null, string kaynak = "Masaustu")
        {
            YoneticiYetkisiKontrolEt(oturum, "Araci bakima alma");

            using (var conn = _db.BaglantiOlustur())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int eskiDurum;
                        using (var cmdKontrol = new SqlCommand(
                            "SELECT durum_kodu FROM araclar WITH (UPDLOCK, ROWLOCK) WHERE arac_id = @id;", conn, tx))
                        {
                            cmdKontrol.Parameters.AddWithValue("@id", aracId);
                            object val = cmdKontrol.ExecuteScalar();
                            if (val == null)
                                throw new InvalidOperationException("Arac bulunamadi.");
                            eskiDurum = Convert.ToInt32(val);
                        }

                        if (eskiDurum == 2)
                            throw new InvalidOperationException("Kirada olan arac once teslim alinmadan bakima alinamaz.");

                        using (var cmdBakim = new SqlCommand(
                            "INSERT INTO bakimlar (arac_id, bakim_tarihi, aciklama, maliyet) VALUES (@id, CAST(GETDATE() AS date), @aciklama, @maliyet);", conn, tx))
                        {
                            cmdBakim.Parameters.AddWithValue("@id", aracId);
                            cmdBakim.Parameters.AddWithValue("@aciklama", string.IsNullOrWhiteSpace(aciklama) ? "Periyodik bakim" : aciklama.Trim());
                            cmdBakim.Parameters.AddWithValue("@maliyet", maliyet);
                            cmdBakim.ExecuteNonQuery();
                        }

                        using (var cmdArac = new SqlCommand(
                            "UPDATE araclar SET durum_kodu = 3 WHERE arac_id = @id;", conn, tx))
                        {
                            cmdArac.Parameters.AddWithValue("@id", aracId);
                            cmdArac.ExecuteNonQuery();
                        }

                        string rolAdi = (oturum ?? OturumBaglami.AktifMasaustuOturumu)?.Rol.ToString() ?? "Yonetici";
                        _db.LogYaz(conn, tx, kaynak, "BAKIMA_AL",
                            $"Rol={rolAdi} | AracId={aracId} | EskiDurum={eskiDurum} -> YeniDurum=3 | Aciklama={aciklama} | Maliyet={maliyet:N2} | Zaman={DateTime.Now:O}");

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void BakimdanCikar(int aracId, OturumBilgisi oturum = null, string kaynak = "Masaustu")
        {
            YoneticiYetkisiKontrolEt(oturum, "Bakimdan cikarma");

            using (var conn = _db.BaglantiOlustur())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int eskiDurum;
                        using (var cmdKontrol = new SqlCommand(
                            "SELECT durum_kodu FROM araclar WITH (UPDLOCK, ROWLOCK) WHERE arac_id = @id;", conn, tx))
                        {
                            cmdKontrol.Parameters.AddWithValue("@id", aracId);
                            object val = cmdKontrol.ExecuteScalar();
                            if (val == null)
                                throw new InvalidOperationException("Arac bulunamadi.");
                            eskiDurum = Convert.ToInt32(val);
                        }

                        if (eskiDurum == 2)
                            throw new InvalidOperationException("Kirada olan arac bakimdan cikarma ile musait yapilamaz; teslim alma islemini kullanin.");

                        using (var cmdArac = new SqlCommand(
                            "UPDATE araclar SET durum_kodu = 1, son_bakim_tarihi = CAST(GETDATE() AS date) WHERE arac_id = @id;", conn, tx))
                        {
                            cmdArac.Parameters.AddWithValue("@id", aracId);
                            cmdArac.ExecuteNonQuery();
                        }

                        string rolAdi = (oturum ?? OturumBaglami.AktifMasaustuOturumu)?.Rol.ToString() ?? "Yonetici";
                        _db.LogYaz(conn, tx, kaynak, "MUSAIT_YAP",
                            $"Rol={rolAdi} | AracId={aracId} | EskiDurum={eskiDurum} -> YeniDurum=1 | Zaman={DateTime.Now:O}");

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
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

        public (int Toplam, int Musait, int Kirada, int Bakimda) FiloOzetiGetir()
        {
            DataTable dt = _db.ExecuteQuery(@"
                SELECT COUNT(*) AS Toplam,
                       COALESCE(SUM(CASE WHEN durum_kodu = 1 THEN 1 ELSE 0 END), 0) AS Musait,
                       COALESCE(SUM(CASE WHEN durum_kodu = 2 THEN 1 ELSE 0 END), 0) AS Kirada,
                       COALESCE(SUM(CASE WHEN durum_kodu = 3 THEN 1 ELSE 0 END), 0) AS Bakimda
                FROM araclar;");

            if (dt.Rows.Count == 0)
                return (0, 0, 0, 0);

            DataRow r = dt.Rows[0];
            return (
                Convert.ToInt32(r["Toplam"]),
                Convert.ToInt32(r["Musait"]),
                Convert.ToInt32(r["Kirada"]),
                Convert.ToInt32(r["Bakimda"])
            );
        }
    }
}
