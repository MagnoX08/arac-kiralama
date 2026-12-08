using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using arackira.Models;

namespace arackira.Data
{
    public class AracDeposu
    {
        private readonly VeriTabani _veriTabani;

        public AracDeposu(VeriTabani veriTabani)
        {
            _veriTabani = veriTabani ?? throw new ArgumentNullException(nameof(veriTabani));
        }

        public List<Arac> TumAraclariGetir()
        {
            const string sql = @"
                SELECT arac_id, plaka, marka, model, gunluk_ucret, tur, durum_kodu, ek_ozellik
                FROM araclar
                ORDER BY arac_id;";

            DataTable dt = _veriTabani.TabloGetir(sql);
            var araclar = new List<Arac>(dt.Rows.Count);

            foreach (DataRow satir in dt.Rows)
            {
                araclar.Add(SatirdanAracOlustur(satir));
            }

            return araclar;
        }

        public int AracEkle(Arac arac, string marka, string model, int ekOzellik)
        {
            if (arac == null)
                throw new ArgumentNullException(nameof(arac));

            if (string.IsNullOrWhiteSpace(marka))
                throw new ArgumentException("Marka boş olamaz.", nameof(marka));

            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Model boş olamaz.", nameof(model));

            const string sql = @"
                INSERT INTO araclar (plaka, marka, model, gunluk_ucret, tur, durum_kodu, ek_ozellik)
                VALUES (@plaka, @marka, @model, @gunluk_ucret, @tur, @durum_kodu, @ek_ozellik);";

            return _veriTabani.KomutCalistir(
                sql,
                new NpgsqlParameter("@plaka", arac.Plaka),
                new NpgsqlParameter("@marka", marka.Trim()),
                new NpgsqlParameter("@model", model.Trim()),
                new NpgsqlParameter("@gunluk_ucret", arac.GunlukUcret.Tutar),
                new NpgsqlParameter("@tur", arac.TurKodu),
                new NpgsqlParameter("@durum_kodu", arac.DurumKodu),
                new NpgsqlParameter("@ek_ozellik", ekOzellik));
        }

        public void BakimaGonder(int aracId, string aciklama, decimal maliyet)
        {
            if (aracId <= 0)
                throw new ArgumentOutOfRangeException(nameof(aracId), "Geçerli bir araç seçilmelidir.");

            if (string.IsNullOrWhiteSpace(aciklama))
                throw new ArgumentException("Bakım açıklaması boş olamaz.", nameof(aciklama));

            if (maliyet < 0)
                throw new ArgumentOutOfRangeException(nameof(maliyet), "Bakım maliyeti negatif olamaz.");

            const string ekleSql = @"
                INSERT INTO bakimlar (arac_id, bakim_tarihi, aciklama, maliyet)
                VALUES (@arac_id, CURRENT_DATE, @aciklama, @maliyet);";

            _veriTabani.KomutCalistir(
                ekleSql,
                new NpgsqlParameter("@arac_id", aracId),
                new NpgsqlParameter("@aciklama", aciklama.Trim()),
                new NpgsqlParameter("@maliyet", maliyet));

            const string guncelleSql = @"
                UPDATE araclar
                SET durum_kodu = 3
                WHERE arac_id = @arac_id;";

            _veriTabani.KomutCalistir(
                guncelleSql,
                new NpgsqlParameter("@arac_id", aracId));
        }

        public void BakimdanCikar(int aracId)
        {
            if (aracId <= 0)
                throw new ArgumentOutOfRangeException(nameof(aracId), "Geçerli bir araç seçilmelidir.");

            const string guncelleSql = @"
                UPDATE araclar
                SET durum_kodu = 1
                WHERE arac_id = @arac_id;";

            _veriTabani.KomutCalistir(
                guncelleSql,
                new NpgsqlParameter("@arac_id", aracId));
        }

        private Arac SatirdanAracOlustur(DataRow satir)
        {
            int id = Convert.ToInt32(satir["arac_id"]);
            string plaka = Convert.ToString(satir["plaka"]);
            string marka = Convert.ToString(satir["marka"]);
            string model = Convert.ToString(satir["model"]);
            string markaModel = $"{marka} {model}".Trim();
            decimal gunlukTutar = Convert.ToDecimal(satir["gunluk_ucret"]);
            int tur = Convert.ToInt32(satir["tur"]);
            int durumKodu = Convert.ToInt32(satir["durum_kodu"]);
            int ekOzellik = satir["ek_ozellik"] == DBNull.Value ? 0 : Convert.ToInt32(satir["ek_ozellik"]);

            var ucret = new Para(gunlukTutar, "TRY");

            switch (tur)
            {
                case 1:
                    int kapiSayisi = (ekOzellik >= 2 && ekOzellik <= 5) ? ekOzellik : 4;
                    return new Otomobil(id, plaka, markaModel, ucret, durumKodu, kapiSayisi);

                case 2:
                    int koltukSayisi = (ekOzellik >= 6 && ekOzellik <= 35) ? ekOzellik : 14;
                    return new Minibus(id, plaka, markaModel, ucret, durumKodu, koltukSayisi);

                case 3:
                    double yukKg = (ekOzellik > 0 && ekOzellik <= 7500) ? ekOzellik : 1500.0;
                    return new Kamyonet(id, plaka, markaModel, ucret, durumKodu, yukKg);

                default:
                    throw new InvalidOperationException($"Tanımsız araç türü kodu: {tur}");
            }
        }
    }
}