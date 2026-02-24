using System.Data.SqlClient;

namespace Kolera.Baglanti
{
    public class BaglantiTestService
    {
        public bool Test(string connectionString)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                return true;
            }
        }
    }
}