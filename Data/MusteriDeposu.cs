using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using arackira.Models;

namespace arackira.Data
{
    public class MusteriDeposu
    {
        private readonly VeriTabani _veriTabani;

        public MusteriDeposu(VeriTabani veriTabani)
        {
            _veriTabani = veriTabani ?? throw new ArgumentNullException(nameof(veriTabani));
        }

        public List<Musteri> TumMusterileriGetir()
        {
            const string sql = @"
                SELECT musteri_id, ad_soyad, ehliyet_no, telefon, adres
                FROM musteriler
                ORDER BY musteri_id;";

            DataTable dt = _veriTabani.TabloGetir(sql);
            var musteriler = new List<Musteri>(dt.Rows.Count);

            foreach (DataRow satir in dt.Rows)
            {
                int id = Convert.ToInt32(satir["musteri_id"]);
                string adSoyad = Convert.ToString(satir["ad_soyad"]);
                string ehliyetNo = Convert.ToString(satir["ehliyet_no"]);
                string telefon = satir["telefon"] == DBNull.Value
                    ? "Belirtilmedi"
                    : Convert.ToString(satir["telefon"]);

                musteriler.Add(new Musteri(id, adSoyad, telefon, ehliyetNo));
            }

            return musteriler;
        }

        public int MusteriEkle(Musteri musteri)
        {
            if (musteri == null)
                throw new ArgumentNullException(nameof(musteri));

            const string sql = @"
                INSERT INTO musteriler (ad_soyad, ehliyet_no, telefon, adres)
                VALUES (@ad_soyad, @ehliyet_no, @telefon, @adres);";

            return _veriTabani.KomutCalistir(
                sql,
                new NpgsqlParameter("@ad_soyad", musteri.AdSoyad),
                new NpgsqlParameter("@ehliyet_no", musteri.EhliyetNo),
                new NpgsqlParameter("@telefon", (object)musteri.Telefon ?? DBNull.Value),
                new NpgsqlParameter("@adres", DBNull.Value));
        }
    }
}