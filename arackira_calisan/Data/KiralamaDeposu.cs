using System;
using System.Data;
using System.Data.SqlClient;
using arackira.Models;
using arackira.Services;

namespace arackira.Data
{
    public class KiralamaDeposu
    {
        private readonly VeriTabani _db;

        public KiralamaDeposu(VeriTabani db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public bool TarihCakismasiVarMi(int aracId, DateTime alis, DateTime iade)
        {
            object sonuc = _db.ExecuteScalar(
                @"SELECT COUNT(*) FROM kiralamalar
                  WHERE arac_id = @aracId
                    AND durum = N'Aktif'
                    AND alis_tarihi <= @iade
                    AND planlanan_iade_tarihi >= @alis;",
                new SqlParameter("@aracId", aracId),
                new SqlParameter("@alis", alis.Date),
                new SqlParameter("@iade", iade.Date));

            return Convert.ToInt32(sonuc) > 0;
        }

        public DataRow AktifKiralamaBilgisiGetir(int aracId)
        {
            DataTable dt = _db.ExecuteQuery(@"
                SELECT TOP (1)
                       k.kiralama_id, k.arac_id, k.musteri_id, k.alis_tarihi, k.planlanan_iade_tarihi,
                       a.gunluk_fiyat, m.ad_soyad
                FROM kiralamalar k
                JOIN araclar a ON k.arac_id = a.arac_id
                JOIN musteriler m ON k.musteri_id = m.musteri_id
                WHERE k.arac_id = @aracId AND k.durum = N'Aktif'
                ORDER BY k.kiralama_id DESC;",
                new SqlParameter("@aracId", aracId));

            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public int KiralamaOlustur(Kiralama kiralama, string odemeYontemi, OturumBilgisi oturum = null, string kaynak = "Masaustu")
        {
            OturumBilgisi etkin = oturum ?? OturumBaglami.AktifMasaustuOturumu;
            if (etkin != null)
            {
                YetkiKontrolu.OturumZorunlu(etkin);
                if (etkin.Rol == KullaniciRolu.Musteri)
                {
                    if (!etkin.BagliMusteriId.HasValue || kiralama.Musteri.MusteriId != etkin.BagliMusteriId.Value)
                        throw new UnauthorizedAccessException("Musteri rolunde yalnizca kendi adiniza kiralama olusturabilirsiniz.");
                }
            }

            using (var conn = _db.BaglantiOlustur())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmdKilit = new SqlCommand(
                            "SELECT durum_kodu FROM araclar WITH (UPDLOCK, ROWLOCK) WHERE arac_id = @aracId;", conn, tx))
                        {
                            cmdKilit.Parameters.AddWithValue("@aracId", kiralama.Arac.AracId);
                            object durumVal = cmdKilit.ExecuteScalar();
                            if (durumVal == null || Convert.ToInt32(durumVal) != 1)
                                throw new InvalidOperationException("Secilen arac musait durumda degildir.");
                        }

                        using (var cmdCakisma = new SqlCommand(@"
                            SELECT COUNT(*) FROM kiralamalar
                            WHERE arac_id = @aracId
                              AND durum = N'Aktif'
                              AND alis_tarihi <= @iade
                              AND planlanan_iade_tarihi >= @alis;", conn, tx))
                        {
                            cmdCakisma.Parameters.AddWithValue("@aracId", kiralama.Arac.AracId);
                            cmdCakisma.Parameters.AddWithValue("@alis", kiralama.AlisTarihi);
                            cmdCakisma.Parameters.AddWithValue("@iade", kiralama.PlanlananIadeTarihi);
                            if (Convert.ToInt32(cmdCakisma.ExecuteScalar()) > 0)
                                throw new InvalidOperationException("Secilen tarih araligi mevcut bir kiralama ile cakisiyor.");
                        }

                        int kiralamaId;
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO kiralamalar (musteri_id, arac_id, alis_tarihi, planlanan_iade_tarihi, durum)
                            OUTPUT INSERTED.kiralama_id
                            VALUES (@musteriId, @aracId, @alis, @iade, N'Aktif');", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@musteriId", kiralama.Musteri.MusteriId);
                            cmd.Parameters.AddWithValue("@aracId", kiralama.Arac.AracId);
                            cmd.Parameters.AddWithValue("@alis", kiralama.AlisTarihi);
                            cmd.Parameters.AddWithValue("@iade", kiralama.PlanlananIadeTarihi);
                            kiralamaId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (var cmdOdeme = new SqlCommand(@"
                            INSERT INTO odemeler (kiralama_id, temel_tutar, ek_ceza_tutar, toplam_tutar, odeme_yontemi)
                            VALUES (@kid, @temel, 0, @toplam, @yontem);", conn, tx))
                        {
                            cmdOdeme.Parameters.AddWithValue("@kid", kiralamaId);
                            cmdOdeme.Parameters.AddWithValue("@temel", kiralama.HesaplananTemelTutar.Tutar);
                            cmdOdeme.Parameters.AddWithValue("@toplam", kiralama.HesaplananTemelTutar.Tutar);
                            cmdOdeme.Parameters.AddWithValue("@yontem", odemeYontemi);
                            cmdOdeme.ExecuteNonQuery();
                        }

                        using (var cmdArac = new SqlCommand(
                            "UPDATE araclar SET durum_kodu = 2 WHERE arac_id = @aracId;", conn, tx))
                        {
                            cmdArac.Parameters.AddWithValue("@aracId", kiralama.Arac.AracId);
                            cmdArac.ExecuteNonQuery();
                        }

                        string rolAdi = etkin?.Rol.ToString() ?? "Musteri";
                        _db.LogYaz(conn, tx, kaynak, "KIRALAMA_OLUSTUR",
                            $"Rol={rolAdi} | MusteriId={kiralama.Musteri.MusteriId} | KiralamaId={kiralamaId} | AracId={kiralama.Arac.AracId} | Plaka={kiralama.Arac.Plaka} | EskiDurum=1 -> YeniDurum=2 | Zaman={DateTime.Now:O}");

                        tx.Commit();
                        return kiralamaId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable AktifKiralamalariGetir()
        {
            return _db.ExecuteQuery(@"
                SELECT k.kiralama_id AS ""Kiralama ID"",
                       k.arac_id AS ""Arac ID"",
                       a.plaka AS ""Plaka"",
                       a.marka_model AS ""Arac"",
                       m.ad_soyad AS ""Musteri"",
                       k.alis_tarihi AS ""Alis Tarihi"",
                       k.planlanan_iade_tarihi AS ""Planlanan Iade"",
                       a.gunluk_fiyat AS ""Baz Gunluk Fiyat"",
                       COALESCE(o.temel_tutar, 0) AS ""Odenen Temel""
                FROM kiralamalar k
                JOIN musteriler m ON k.musteri_id = m.musteri_id
                JOIN araclar a ON k.arac_id = a.arac_id
                LEFT JOIN odemeler o ON k.kiralama_id = o.kiralama_id
                WHERE k.durum = N'Aktif'
                ORDER BY k.kiralama_id DESC;");
        }

        public DataTable MusteriKiralamalariniGetir(int bagliMusteriId)
        {
            return _db.ExecuteQuery(@"
                SELECT k.kiralama_id AS ""Kiralama ID"",
                       a.plaka AS ""Plaka"",
                       a.marka_model AS ""Arac"",
                       k.alis_tarihi AS ""Alis Tarihi"",
                       k.planlanan_iade_tarihi AS ""Planlanan Iade"",
                       k.gercek_iade_tarihi AS ""Gercek Iade"",
                       k.durum AS ""Durum"",
                       COALESCE(o.toplam_tutar, 0) AS ""Toplam Tutar (TL)""
                FROM kiralamalar k
                JOIN araclar a ON k.arac_id = a.arac_id
                LEFT JOIN odemeler o ON k.kiralama_id = o.kiralama_id
                WHERE k.musteri_id = @mid
                ORDER BY k.kiralama_id DESC;",
                new SqlParameter("@mid", bagliMusteriId));
        }

        public void TeslimAl(int kiralamaId, int aracId, DateTime gercekIade, Para ekVeCezaUcreti, string notlar, OturumBilgisi oturum = null, string kaynak = "Masaustu")
        {
            OturumBilgisi etkin = oturum ?? OturumBaglami.AktifMasaustuOturumu;
            if (etkin != null)
                YetkiKontrolu.YoneticiZorunlu(etkin, "Arac teslim alma");

            using (var oturumLog = new KiralamaKayitOturumu(_db, kiralamaId, kaynak))
            {
                using (var conn = _db.BaglantiOlustur())
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        try
                        {
                            using (var cmdK = new SqlCommand(@"
                                UPDATE kiralamalar
                                SET gercek_iade_tarihi = @iade,
                                    hasar_yakit_notu = @notlar,
                                    durum = N'Tamamlandi'
                                WHERE kiralama_id = @kid AND durum = N'Aktif';", conn, tx))
                            {
                                cmdK.Parameters.AddWithValue("@kid", kiralamaId);
                                cmdK.Parameters.AddWithValue("@iade", gercekIade.Date);
                                cmdK.Parameters.AddWithValue("@notlar", string.IsNullOrWhiteSpace(notlar) ? "Sorunsuz teslim" : notlar.Trim());
                                int etkilenen = cmdK.ExecuteNonQuery();
                                if (etkilenen == 0)
                                    throw new InvalidOperationException("Aktif kiralama kaydi bulunamadi veya zaten kapatilmis.");
                            }

                            using (var cmdO = new SqlCommand(@"
                                UPDATE odemeler
                                SET ek_ceza_tutar = @ek,
                                    toplam_tutar = temel_tutar + @ek
                                WHERE kiralama_id = @kid;", conn, tx))
                            {
                                cmdO.Parameters.AddWithValue("@kid", kiralamaId);
                                cmdO.Parameters.AddWithValue("@ek", ekVeCezaUcreti.Tutar);
                                cmdO.ExecuteNonQuery();
                            }

                            using (var cmdA = new SqlCommand(
                                "UPDATE araclar SET durum_kodu = 1 WHERE arac_id = @aracId;", conn, tx))
                            {
                                cmdA.Parameters.AddWithValue("@aracId", aracId);
                                cmdA.ExecuteNonQuery();
                            }

                            string rolAdi = etkin?.Rol.ToString() ?? "Yonetici";
                            _db.LogYaz(conn, tx, kaynak, "TESLIM_AL",
                                $"Rol={rolAdi} | KiralamaId={kiralamaId} | AracId={aracId} | EskiDurum=2 -> YeniDurum=1 | EkCeza={ekVeCezaUcreti} | Zaman={DateTime.Now:O}");

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                oturumLog.KapatmaBilgisiniAyarla($"Iade={gercekIade:yyyy-MM-dd}, EkCeza={ekVeCezaUcreti}, Not={notlar}");
            }
        }

        public Sure MusteriToplamKiralamaSuresi(int musteriId)
        {
            DataTable dt = _db.ExecuteQuery(
                @"SELECT alis_tarihi, COALESCE(gercek_iade_tarihi, planlanan_iade_tarihi) AS bitis
                  FROM kiralamalar WHERE musteri_id = @mid;",
                new SqlParameter("@mid", musteriId));

            Sure toplam = new Sure(0);
            foreach (DataRow row in dt.Rows)
            {
                DateTime bas = Convert.ToDateTime(row["alis_tarihi"]).Date;
                DateTime bit = Convert.ToDateTime(row["bitis"]).Date;
                int gun = Math.Max(1, (int)(bit - bas).TotalDays);
                toplam = toplam + new Sure(gun);
            }
            return toplam;
        }
    }
}
