using System.Data;
using Npgsql;

namespace arackira.Data
{
    public class VeriTabani
    {
        private readonly string _connectionString;

        public VeriTabani(string connectionString)
        {
            _connectionString = connectionString;
        }

        public NpgsqlConnection BaglantiOlustur()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public DataTable ExecuteQuery(string sql, params NpgsqlParameter[] parameters)
        {
            using (var conn = BaglantiOlustur())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public int ExecuteNonQuery(string sql, params NpgsqlParameter[] parameters)
        {
            using (var conn = BaglantiOlustur())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(string sql, params NpgsqlParameter[] parameters)
        {
            using (var conn = BaglantiOlustur())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
