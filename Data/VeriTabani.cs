using System;
using System.Data;
using Npgsql;

namespace arackira.Data
{
    public class VeriTabani
    {
        private readonly string _baglantiCumlesi;

        public VeriTabani(string baglantiCumlesi = null)
        {
            _baglantiCumlesi = string.IsNullOrWhiteSpace(baglantiCumlesi)
                ? "Host=localhost;Port=5432;Database=arackira_db;Username=postgres;Password=postgres;"
                : baglantiCumlesi;
        }

        public NpgsqlConnection BaglantiOlustur()
        {
            return new NpgsqlConnection(_baglantiCumlesi);
        }

        public bool BaglantiTesti()
        {
            using (var conn = BaglantiOlustur())
            {
                conn.Open();
                return conn.State == ConnectionState.Open;
            }
        }

        public int KomutCalistir(string sql, params NpgsqlParameter[] parametreler)
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL sorgusu boş olamaz.", nameof(sql));

            using (var conn = BaglantiOlustur())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (parametreler != null && parametreler.Length > 0)
                        cmd.Parameters.AddRange(parametreler);

                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable TabloGetir(string sql, params NpgsqlParameter[] parametreler)
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL sorgusu boş olamaz.", nameof(sql));

            var tablo = new DataTable();

            using (var conn = BaglantiOlustur())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (parametreler != null && parametreler.Length > 0)
                        cmd.Parameters.AddRange(parametreler);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(tablo);
                    }
                }
            }

            return tablo;
        }
    }
}