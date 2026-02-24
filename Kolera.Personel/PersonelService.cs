using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Kolera.Personel.Models;

namespace Kolera.Personel.Services
{
    public class PersonelService
    {
        private readonly string _connectionString;

        public PersonelService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ---------- GET LIST ----------
        public async Task<DataTable> GetPersonellerAsync(int? id = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("PERSONELLER", conn))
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
        public async Task AddPersonelAsync(Personel_Model p) => await ExecuteNonQueryAsync('I', p);

        // ---------- UPDATE ----------
        public async Task UpdatePersonelAsync(Personel_Model p) => await ExecuteNonQueryAsync('U', p);

        // ---------- DELETE ----------
        public async Task DeletePersonelAsync(int id) => await ExecuteNonQueryAsync('D', new Personel_Model { ID = id });

        // ---------- Ortak Non-Query Method ----------
        private async Task ExecuteNonQueryAsync(char islem, Personel_Model p)
        {
            // Parametre boyutları (tablodaki VARCHAR uzunluklarına göre)
            var maxLengths = new Dictionary<string, int>
            {
                { "TC_NO", 11 },
                { "ADI", 50 },
                { "SOYADI", 50 },
                { "PERSONEL_DURUMU", 20 },
                { "EHLIYET_SINIFI", 20 },
                { "EHLIYET_IKINCI", 20 },
                { "CINSIYET", 10 },
                { "MEDENI_DUR", 10 },
                { "YONETICI_GOREVI", 100 },
                
                // Buraya ihtiyaca göre diğer VARCHAR alanlarını ekleyebilirsiniz
            };

            // Uzunluk kontrolü
            foreach (var field in maxLengths)
            {
                var prop = p.GetType().GetProperty(field.Key);
                if (prop == null) continue;
                string value = prop.GetValue(p)?.ToString();
                if (!string.IsNullOrEmpty(value) && value.Length > field.Value)
                    throw new Exception($"'{field.Key}' alanı en fazla {field.Value} karakter olabilir. Girdiğiniz değer {value.Length} karakter.");
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("PERSONELLER", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Temel parametreler
                cmd.Parameters.Add("@ISLEM", SqlDbType.Char, 1).Value = islem;
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = p.ID;

                // Örnek bazı VARCHAR ve VARBINARY parametreleri
                cmd.Parameters.Add("@TC_NO", SqlDbType.VarChar, 11).Value = (object)p.TC_NO ?? DBNull.Value;
                cmd.Parameters.Add("@ADI", SqlDbType.VarChar, 50).Value = (object)p.ADI ?? DBNull.Value;
                cmd.Parameters.Add("@SOYADI", SqlDbType.VarChar, 50).Value = (object)p.SOYADI ?? DBNull.Value;
                cmd.Parameters.Add("@PERSONEL_DURUMU", SqlDbType.VarChar, 20).Value = (object)p.PERSONEL_DURUMU ?? DBNull.Value;
                cmd.Parameters.Add("@EHLIYET_SINIFI", SqlDbType.VarChar, 20).Value = (object)p.EHLIYET_SINIFI ?? DBNull.Value;
                cmd.Parameters.Add("@EHLIYET_IKINCI", SqlDbType.VarChar, 20).Value = (object)p.EHLIYET_IKINCI ?? DBNull.Value;
                cmd.Parameters.Add("@CINSIYET", SqlDbType.VarChar, 10).Value = (object)p.CINSIYET ?? DBNull.Value;
                cmd.Parameters.Add("@MEDENI_DUR", SqlDbType.VarChar, 10).Value = (object)p.MEDENI_DUR ?? DBNull.Value;
                cmd.Parameters.Add("@YONETICI_GOREVI", SqlDbType.VarChar, 100).Value = (object)p.YONETICI_GOREVI ?? DBNull.Value;
                

                // RESIM gibi VARBINARY(MAX) alan
                cmd.Parameters.Add("@RESIM", SqlDbType.VarBinary, -1).Value = (object)p.RESIM ?? DBNull.Value;

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
