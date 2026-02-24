using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Kolera.Donem
{
    public class DonemService
    {
        private readonly string _connectionString;

        public DonemService(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        // SP üzerinden INSERT / UPDATE / DELETE
        public async Task<int> SaveGrupAsync(GrupKartModel model)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("GRUPLAR", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IslemTipi", model.IslemTipi);
                cmd.Parameters.AddWithValue("@Id", (object)model.ID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Yil", (object)model.DonemYili ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Ay", (object)model.DonemAyi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Sube", (object)model.DonemSubesi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DonemAdi", (object)model.DonemAdi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GrupAdi", (object)model.DonemGrubu ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Baslangic", (object)model.Baslangic ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Bitis", (object)model.Bitis ?? DBNull.Value);

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
        }

        // GRUP_KARTI tablosundan dönemleri listele
        public async Task<List<GrupKartModel>> GetDonemlerAsync()
        {
            var list = new List<GrupKartModel>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT * FROM GRUP_KARTI ORDER BY BAS_TAR DESC", conn))
            {
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new GrupKartModel
                        {
                            ID = reader["ID"] != DBNull.Value ? Convert.ToInt32(reader["ID"]) : 0,
                            DonemYili = reader["DONEM_YILI"] != DBNull.Value ? Convert.ToInt32(reader["DONEM_YILI"]) : 0,
                            DonemAyi = reader["DONEM_AYI"] != DBNull.Value ? reader["DONEM_AYI"].ToString() : string.Empty,
                            DonemSubesi = reader["DONEM_SUBESI"] != DBNull.Value ? reader["DONEM_SUBESI"].ToString() : string.Empty,
                            DonemAdi = reader["DONEM_ADI"] != DBNull.Value ? reader["DONEM_ADI"].ToString() : string.Empty,
                            DonemGrubu = reader["DONEM_GRUBU"] != DBNull.Value ? reader["DONEM_GRUBU"].ToString() : string.Empty,
                            Baslangic = reader["BAS_TAR"] != DBNull.Value ? Convert.ToDateTime(reader["BAS_TAR"]) : DateTime.MinValue,
                            Bitis = reader["BIT_TAR"] != DBNull.Value ? Convert.ToDateTime(reader["BIT_TAR"]) : DateTime.MinValue
                        });
                    }
                }
            }
            return list;
        }

        // Sertifika sınıfları
        public async Task<List<string>> GetSertifikaSiniflariAsync()
        {
            var list = new List<string>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT DISTINCT SERTIFIKA_SINIFI FROM KURSIYER", conn))
            {
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var sinif = reader[0] != DBNull.Value ? reader[0].ToString() : string.Empty;
                        if (!string.IsNullOrEmpty(sinif))
                            list.Add(sinif);
                    }
                }
            }
            return list;
        }
        public async Task<List<string>> GetOncekiSertifikaSiniflariAsync()
        {
            var list = new List<string>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT DISTINCT SERTIFIKA_SINIFI FROM KURSIYER", conn))
            {
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var sinif = reader[0] != DBNull.Value ? reader[0].ToString() : string.Empty;
                        if (!string.IsNullOrEmpty(sinif))
                            list.Add(sinif);
                    }
                }
            }
            return list;
        }
}
}