using System;
using System.Data;
using Npgsql;
using arackira.Models;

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
                    AND durum = 'Aktif'
                    AND alis_tarihi <= @iade
                    AND planlanan_iade_tarihi >= @alis;",
                new NpgsqlParameter("@aracId", aracId),
                new NpgsqlParameter("@alis", alis.Date),
                new NpgsqlParameter("@iade", iade.Date));

            return Convert.ToInt32(sonuc) > 0;
        }

        public int KiralamaOlustur(Kiralama kiralama, string odemeYontemi)
        {
            using (var conn = _db.BaglantiOlustur())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    int kiralamaId;
                    using (var cmd = new NpgsqlCommand(@"
                        INSERT INTO kiralamalar (musteri_id, arac_id, alis_tarihi, planlanan_iade_tarihi, durum)
                        VALUES (@musteriId, @aracId, @alis, @iade, 'Aktif')
                        RETURNING kiralama_id;", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@musteriId", kiralama.Musteri.MusteriId);
                        cmd.Parameters.AddWithValue("@aracId", kiralama.Arac.AracId);
                        cmd.Parameters.AddWithValue("@alis", kiralama.AlisTarihi);
                        cmd.Parameters.AddWithValue("@iade", kiralama.PlanlananIadeTarihi);
                        kiralamaId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (var cmdOdeme = new NpgsqlCommand(@"
                        INSERT INTO odemeler (kiralama_id, temel_tutar, ek_ceza_tutar, toplam_tutar, odeme_yontemi)
                        VALUES (@kid, @temel, 0, @toplam, @yontem);", conn, tx))
                    {
                        cmdOdeme.Parameters.AddWithValue("@kid", kiralamaId);
                        cmdOdeme.Parameters.AddWithValue("@temel", kiralama.HesaplananTemelTutar.Tutar);
                        cmdOdeme.Parameters.AddWithValue("@toplam", kiralama.HesaplananTemelTutar.Tutar);
                        cmdOdeme.Parameters.AddWithValue("@yontem", odemeYontemi);
                        cmdOdeme.ExecuteNonQuery();
                    }

                    using (var cmdArac = new NpgsqlCommand(
                        "UPDATE araclar SET durum_kodu = 2 WHERE arac_id = @aracId;", conn, tx))
                    {
                        cmdArac.Parameters.AddWithValue("@aracId", kiralama.Arac.AracId);
                        cmdArac.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return kiralamaId;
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
                WHERE k.durum = 'Aktif'
                ORDER BY k.kiralama_id DESC;");
        }

        public void TeslimAl(int kiralamaId, int aracId, DateTime gercekIade, Para ekVeCezaUcreti, string notlar)
        {
            using (var oturum = new KiralamaKayitOturumu(_db, kiralamaId, "TeslimAlmaIslemi"))
            {
                using (var conn = _db.BaglantiOlustur())
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        using (var cmdK = new NpgsqlCommand(@"
                            UPDATE kiralamalar
                            SET gercek_iade_tarihi = @iade,
                                hasar_yakit_notu = @notlar,
                                durum = 'Tamamlandi'
                            WHERE kiralama_id = @kid;", conn, tx))
                        {
                            cmdK.Parameters.AddWithValue("@kid", kiralamaId);
                            cmdK.Parameters.AddWithValue("@iade", gercekIade.Date);
                            cmdK.Parameters.AddWithValue("@notlar", string.IsNullOrWhiteSpace(notlar) ? "Sorunsuz teslim" : notlar.Trim());
                            cmdK.ExecuteNonQuery();
                        }

                        using (var cmdO = new NpgsqlCommand(@"
                            UPDATE odemeler
                            SET ek_ceza_tutar = @ek,
                                toplam_tutar = temel_tutar + @ek
                            WHERE kiralama_id = @kid;", conn, tx))
                        {
                            cmdO.Parameters.AddWithValue("@kid", kiralamaId);
                            cmdO.Parameters.AddWithValue("@ek", ekVeCezaUcreti.Tutar);
                            cmdO.ExecuteNonQuery();
                        }

                        using (var cmdA = new NpgsqlCommand(
                            "UPDATE araclar SET durum_kodu = 1 WHERE arac_id = @aracId;", conn, tx))
                        {
                            cmdA.Parameters.AddWithValue("@aracId", aracId);
                            cmdA.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                oturum.KapatmaBilgisiniAyarla($"Iade={gercekIade:yyyy-MM-dd}, EkCeza={ekVeCezaUcreti}, Not={notlar}");
            }
        }

        public Sure MusteriToplamKiralamaSuresi(int musteriId)
        {
            DataTable dt = _db.ExecuteQuery(
                @"SELECT alis_tarihi, COALESCE(gercek_iade_tarihi, planlanan_iade_tarihi) AS bitis
                  FROM kiralamalar WHERE musteri_id = @mid;",
                new NpgsqlParameter("@mid", musteriId));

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
