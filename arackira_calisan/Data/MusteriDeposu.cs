using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using arackira.Models;

namespace arackira.Data
{
    public class MusteriDeposu
    {
        private readonly VeriTabani _db;

        public MusteriDeposu(VeriTabani db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public DataTable MusteriTablosuGetir()
        {
            return _db.ExecuteQuery(@"
                SELECT musteri_id AS ""ID"",
                       ad_soyad AS ""Ad Soyad"",
                       ehliyet_no AS ""Ehliyet No"",
                       ehliyet_gecerlilik AS ""Ehliyet Gecerlilik"",
                       telefon AS ""Telefon"",
                       adres AS ""Adres""
                FROM musteriler
                ORDER BY musteri_id;");
        }

        public List<Musteri> TumMusterileriGetir()
        {
            DataTable dt = _db.ExecuteQuery("SELECT * FROM musteriler ORDER BY ad_soyad;");
            var liste = new List<Musteri>();
            foreach (DataRow row in dt.Rows)
            {
                var m = new Musteri(
                    row["ad_soyad"].ToString(),
                    row["ehliyet_no"].ToString(),
                    Convert.ToDateTime(row["ehliyet_gecerlilik"]),
                    row["telefon"].ToString(),
                    row["adres"].ToString())
                {
                    MusteriId = Convert.ToInt32(row["musteri_id"])
                };
                liste.Add(m);
            }
            return liste;
        }

        public void MusteriEkle(Musteri m)
        {
            _db.ExecuteNonQuery(
                @"INSERT INTO musteriler (ad_soyad, ehliyet_no, ehliyet_gecerlilik, telefon, adres)
                  VALUES (@ad, @ehliyet, @gecerlilik, @tel, @adres);",
                new NpgsqlParameter("@ad", m.AdSoyad),
                new NpgsqlParameter("@ehliyet", m.EhliyetNo),
                new NpgsqlParameter("@gecerlilik", m.EhliyetGecerlilik),
                new NpgsqlParameter("@tel", m.Telefon),
                new NpgsqlParameter("@adres", m.Adres));
        }

        public void MusteriGuncelle(Musteri m)
        {
            _db.ExecuteNonQuery(
                @"UPDATE musteriler
                  SET ad_soyad = @ad, ehliyet_no = @ehliyet, ehliyet_gecerlilik = @gecerlilik,
                      telefon = @tel, adres = @adres
                  WHERE musteri_id = @id;",
                new NpgsqlParameter("@id", m.MusteriId),
                new NpgsqlParameter("@ad", m.AdSoyad),
                new NpgsqlParameter("@ehliyet", m.EhliyetNo),
                new NpgsqlParameter("@gecerlilik", m.EhliyetGecerlilik),
                new NpgsqlParameter("@tel", m.Telefon),
                new NpgsqlParameter("@adres", m.Adres));
        }
    }
}
