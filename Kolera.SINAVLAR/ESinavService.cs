using System.Data;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Kolera.SINAVLAR.Services
{
    public class ESinavService
    {
        private readonly string _connectionString;

        public ESinavService(string cs)
        {
            _connectionString = cs;
        }

        public async Task<DataTable> GetESinavAsync(int kursiyerId)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("PROSEDUR_ESINAV", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID_KURSIYER", kursiyerId);

                var dt = new DataTable();
                await con.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(reader);
                }

                return dt;

            }
        }

    }
}


