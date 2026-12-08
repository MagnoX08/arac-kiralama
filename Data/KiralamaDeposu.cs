using arackira.Models;
using Npgsql;
using System;
using System.Data;


namespace arackira.Data
{
    public class KiralamaDeposu
    {
        private readonly VeriTabani _veriTabani;

        public KiralamaDeposu(VeriTabani veriTabani)
        {
            _veriTabani = veriTabani ?? throw new ArgumentNullException(nameof(veriTabani));
        }

        public DataTable AktifKiralamalariGetir()
        {
            const string sql = @"
                SELECT k.kiralama_id AS id,
                       m.ad_soyad AS musteri,
                       a.plaka,
                       a.marka,
                       a.model,
                       k.baslangic_tarihi,
                       k.bitis_tarihi,
                       k.gercek_teslim_tarihi,
                       k.toplam_tutar,
                       k.durum_kodu
                FROM kiralamalar k
                INNER JOIN musteriler m ON m.musteri_id = k.musteri_id
                INNER JOIN araclar a ON a.arac_id = k.arac_id
                ORDER BY k.kiralama_id DESC;";

            return _veriTabani.TabloGetir(sql);
        }

        public int KiralamaOlustur(KiralamaKayitOturumu oturum)
        {
            const string aracDurumSorgusu = "SELECT durum_kodu FROM araclar WHERE arac_id = @arac_id FOR UPDATE;";
            const string kiralamaEkleSql = @"
                INSERT INTO kiralamalar (musteri_id, arac_id, baslangic_tarihi, bitis_tarihi, toplam_tutar, durum_kodu)
                VALUES (@musteri_id, @arac_id, @baslangic_tarihi, @bitis_tarihi, @toplam_tutar, 1)
                RETURNING kiralama_id;";
            const string odemeEkleSql = @"
                INSERT INTO odemeler (kiralama_id, tutar, odeme_tarihi, odeme_turu)
                VALUES (@kiralama_id, @tutar, CURRENT_TIMESTAMP, @odeme_turu);";
            const string aracGuncelleSql = @"
                UPDATE araclar
                SET durum_kodu = 2
                WHERE arac_id = @arac_id AND durum_kodu = 1;";

            using (var baglanti = _veriTabani.BaglantiOlustur())
            {
                baglanti.Open();
                using (var tx = baglanti.BeginTransaction())
                {
                    try
                    {
                        int mevcutDurum;
                        using (var kontrolCmd = new NpgsqlCommand(aracDurumSorgusu, baglanti, tx))
                        {
                            kontrolCmd.Parameters.AddWithValue("@arac_id", oturum.AracId);
                            object sonuc = kontrolCmd.ExecuteScalar();

                            if (sonuc == null || sonuc == DBNull.Value)
                                throw new InvalidOperationException("Seçilen araç bulunamadı.");

                            mevcutDurum = Convert.ToInt32(sonuc);
                        }

                        if (mevcutDurum != 1)
                            throw new InvalidOperationException("Seçilen araç şu an kiralama için müsait değil.");

                        int yeniKiralamaId;
                        using (var kiraCmd = new NpgsqlCommand(kiralamaEkleSql, baglanti, tx))
                        {
                            kiraCmd.Parameters.AddWithValue("@musteri_id", oturum.MusteriId);
                            kiraCmd.Parameters.AddWithValue("@arac_id", oturum.AracId);
                            kiraCmd.Parameters.AddWithValue("@baslangic_tarihi", oturum.BaslangicTarihi);
                            kiraCmd.Parameters.AddWithValue("@bitis_tarihi", oturum.BitisTarihi);
                            kiraCmd.Parameters.AddWithValue("@toplam_tutar", oturum.ToplamTutar.Tutar);

                            yeniKiralamaId = Convert.ToInt32(kiraCmd.ExecuteScalar());
                        }

                        using (var odemeCmd = new NpgsqlCommand(odemeEkleSql, baglanti, tx))
                        {
                            odemeCmd.Parameters.AddWithValue("@kiralama_id", yeniKiralamaId);
                            odemeCmd.Parameters.AddWithValue("@tutar", oturum.ToplamTutar.Tutar);
                            odemeCmd.Parameters.AddWithValue("@odeme_turu", OdemeTuruKodunaCevir(oturum.OdemeYontemi));
                            odemeCmd.ExecuteNonQuery();
                        }

                        using (var aracCmd = new NpgsqlCommand(aracGuncelleSql, baglanti, tx))
                        {
                            aracCmd.Parameters.AddWithValue("@arac_id", oturum.AracId);
                            int etkilenen = aracCmd.ExecuteNonQuery();
                            if (etkilenen == 0)
                                throw new InvalidOperationException("Araç durumu 'Kirada' olarak güncellenemedi.");
                        }

                        tx.Commit();
                        return yeniKiralamaId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void KiralamaTeslimAl(int kiralamaId, DateTime teslimTarihi)
        {
            const string kiralamaBilgiSql = @"
                SELECT arac_id, durum_kodu
                FROM kiralamalar
                WHERE kiralama_id = @kiralama_id
                FOR UPDATE;";

            const string kiralamaGuncelleSql = @"
                UPDATE kiralamalar
                SET gercek_teslim_tarihi = @teslim_tarihi,
                    durum_kodu = 2
                WHERE kiralama_id = @kiralama_id;";

            const string aracMusaitYapSql = @"
                UPDATE araclar
                SET durum_kodu = 1
                WHERE arac_id = @arac_id;";

            using (var baglanti = _veriTabani.BaglantiOlustur())
            {
                baglanti.Open();
                using (var tx = baglanti.BeginTransaction())
                {
                    try
                    {
                        int aracId;
                        int mevcutDurum;

                        using (var bilgiCmd = new NpgsqlCommand(kiralamaBilgiSql, baglanti, tx))
                        {
                            bilgiCmd.Parameters.AddWithValue("@kiralama_id", kiralamaId);
                            using (var reader = bilgiCmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("Seçilen kiralama kaydı bulunamadı.");

                                aracId = Convert.ToInt32(reader["arac_id"]);
                                mevcutDurum = Convert.ToInt32(reader["durum_kodu"]);
                            }
                        }

                        if (mevcutDurum == 2)
                            throw new InvalidOperationException("Bu kiralama zaten teslim alınmış.");

                        using (var kiraCmd = new NpgsqlCommand(kiralamaGuncelleSql, baglanti, tx))
                        {
                            kiraCmd.Parameters.AddWithValue("@kiralama_id", kiralamaId);
                            kiraCmd.Parameters.AddWithValue("@teslim_tarihi", teslimTarihi.Date);
                            kiraCmd.ExecuteNonQuery();
                        }

                        using (var aracCmd = new NpgsqlCommand(aracMusaitYapSql, baglanti, tx))
                        {
                            aracCmd.Parameters.AddWithValue("@arac_id", aracId);
                            aracCmd.ExecuteNonQuery();
                        }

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

        private static short OdemeTuruKodunaCevir(string odemeYontemi)
        {
            if (string.IsNullOrWhiteSpace(odemeYontemi))
                return 1;

            switch (odemeYontemi.Trim().ToLowerInvariant())
            {
                case "nakit":
                    return 1;
                case "kart":
                case "kredi karti":
                case "kredi kartı":
                case "banka karti":
                case "banka kartı":
                case "havale":
                case "eft":
                    return 2;
                default:
                    return short.TryParse(odemeYontemi, out short kod) ? kod : (short)1;
            }
        }
    }
}