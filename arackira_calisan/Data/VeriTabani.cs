using System;
using System.Data;
using System.Data.SqlClient;

namespace arackira.Data
{
    public class VeriTabani
    {
        private readonly string _connectionString;

        public VeriTabani(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Baglanti dizesi bos olamaz.", nameof(connectionString));
            _connectionString = connectionString;
        }

        public SqlConnection BaglantiOlustur()
        {
            return new SqlConnection(_connectionString);
        }

        public DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = BaglantiOlustur())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = BaglantiOlustur())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = BaglantiOlustur())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public void LogYaz(string kaynakAdi, string islemTipi, string detay)
        {
            ExecuteNonQuery(
                "INSERT INTO islem_loglari (kaynak_adi, islem_tipi, detay) VALUES (@k, @t, @d);",
                new SqlParameter("@k", string.IsNullOrWhiteSpace(kaynakAdi) ? "Sistem" : kaynakAdi),
                new SqlParameter("@t", string.IsNullOrWhiteSpace(islemTipi) ? "BILGI" : islemTipi),
                new SqlParameter("@d", detay ?? string.Empty));
        }

        public void LogYaz(SqlConnection conn, SqlTransaction tx, string kaynakAdi, string islemTipi, string detay)
        {
            using (var cmd = new SqlCommand(
                "INSERT INTO islem_loglari (kaynak_adi, islem_tipi, detay) VALUES (@k, @t, @d);", conn, tx))
            {
                cmd.Parameters.AddWithValue("@k", string.IsNullOrWhiteSpace(kaynakAdi) ? "Sistem" : kaynakAdi);
                cmd.Parameters.AddWithValue("@t", string.IsNullOrWhiteSpace(islemTipi) ? "BILGI" : islemTipi);
                cmd.Parameters.AddWithValue("@d", detay ?? string.Empty);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
