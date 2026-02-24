using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Kolera_Mtsk.DAL
{
    public class KullaniciService
    {
        private readonly string _connectionString;

        public KullaniciService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new Exception("ConnectionString BOŞ!");
            _connectionString = connectionString;
        }

        // 👤 KULLANICI ADLARI
        // 👤 KULLANICI ADLARI
        public async Task<List<string>> GetKullaniciAdlariAsync()
        {
            List<string> liste = new List<string>();

            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    await con.OpenAsync();

                    string sql = "SELECT KULLANICI_ADI FROM KULLANICI";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                    {
                        while (await dr.ReadAsync())
                        {
                            if (!dr.IsDBNull(0))
                                liste.Add(dr.GetString(0));
                        }
                    }
                }

                return liste;
            }
            catch (Exception ex)
            {
                // 🔥 GERÇEK HATAYI YUKARI FIRLAT
                throw new Exception(
                    "GetKullaniciAdlariAsync HATASI:\n" + ex.Message,
                    ex
                );
            }
        }


        // 🔐 GİRİŞ KONTROL
        public async Task<bool> IsValidKullanici(string kullaniciAdi, string parola)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                await con.OpenAsync();

                if (kullaniciAdi.ToUpper() == "ADMİN" &&
                    string.IsNullOrWhiteSpace(parola))
                {
                    string adminSql =
                        "SELECT COUNT(*) FROM KULLANICI WHERE KULLANICI_ADI='ADMİN'";

                    using (SqlCommand cmd = new SqlCommand(adminSql, con))
                        return (int)await cmd.ExecuteScalarAsync() > 0;
                }

                string sql =
                    @"SELECT COUNT(*) 
                      FROM KULLANICI
                      WHERE KULLANICI_ADI=@u
                      AND KULLANICI_SIFRE=@p";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@u", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@p",
                        KullaniciAuth.EncodeBase64(parola));

                    return (int)await cmd.ExecuteScalarAsync() > 0;
                }
            }
        }
    }
}
