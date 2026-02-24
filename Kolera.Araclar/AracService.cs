using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Kolera.Araclar.Services.Models;

namespace Kolera.Araclar.Services
{
    public class AracService
    {
        private readonly string _connectionString;

        public AracService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ---------- GET LIST ----------
        public async Task<DataTable> GetAraclarAsync(int? id = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("ARACLAR", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ISLEM", "S");
                cmd.Parameters.AddWithValue("@ID", (object)id ?? DBNull.Value);

                await Task.Run(() => da.Fill(dt));
            }

            return dt;
        }

        // ---------- INSERT ----------
        public async Task AddAracAsync(Arac_Model a) => await ExecuteNonQueryAsync('I', a);

        // ---------- UPDATE ----------
        public async Task UpdateAracAsync(Arac_Model a) => await ExecuteNonQueryAsync('U', a);

        // ---------- DELETE ----------
        public async Task DeleteAracAsync(int id) => await ExecuteNonQueryAsync('D', new Arac_Model { ID = id });

        // ---------- PASİF YAP ----------
        public async Task PasifYapAsync(int id) => await ExecuteNonQueryAsync('P', new Arac_Model { ID = id });

        // ---------- Ortak non-query method ----------
        private async Task ExecuteNonQueryAsync(char islem, Arac_Model a)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("ARACLAR", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ISLEM", islem);
                cmd.Parameters.AddWithValue("@ID", a.ID);
                cmd.Parameters.AddWithValue("@ARAC_TIPI", (object)a.ARAC_TIPI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ARAC_PLAKA", (object)a.ARAC_PLAKA ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DURUMU", (object)a.DURUMU ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RENGI", (object)a.RENGI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VITES_TURU", (object)a.VITES_TURU ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MODEL", (object)a.MODEL ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MUHAYENE_TAR", (object)a.MUHAYENE_TAR ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AKT", (object)a.AKT ?? DBNull.Value);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
