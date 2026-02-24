using Kolera.Donemler;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Kolera.Donem.Services
{
    public class DonemGrupService : IDonemGrupService
    {
        private readonly string _connectionString;

        public DonemGrupService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<DonemGrupModel>> ListeAsync()
        {
            var list = new List<DonemGrupModel>();

            using (var connection = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("DONEMGRUP", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ISLEM", "L");

                await connection.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new DonemGrupModel
                        {
                            ID = Convert.ToInt32(reader["ID"]),

                            DonemYili = reader["DONEM_YILI"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(reader["DONEM_YILI"]),

                            DonemAyi = reader["DONEM_AYI"] == DBNull.Value
                                ? ""
                                : reader["DONEM_AYI"].ToString(),

                            DonemSubesi = reader["DONEM_SUBESI"] == DBNull.Value
                                ? ""
                                : reader["DONEM_SUBESI"].ToString(),

                            DonemAdi = reader["DONEM_ADI"] == DBNull.Value
                                ? ""
                                : reader["DONEM_ADI"].ToString(),

                            DonemGrubu = reader["DONEM_GRUBU"] == DBNull.Value
                                ? ""
                                : reader["DONEM_GRUBU"].ToString(),

                            BasTar = reader["BAS_TAR"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["BAS_TAR"]),

                            BitTar = reader["BIT_TAR"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["BIT_TAR"])
                        });
                    }
                }
            }

            return list;
        }

        public async Task<int> EkleAsync(DonemGrupModel model)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("DONEMGRUP", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ISLEM", "I");
                cmd.Parameters.AddWithValue("@YIL", model.DonemYili);
                cmd.Parameters.AddWithValue("@AY", (object)model.DonemAyi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SUBE", (object)model.DonemSubesi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DONEM_ADI", (object)model.DonemAdi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GRUP_ADI", (object)model.DonemGrubu ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BAS_TAR", model.BasTar);
                cmd.Parameters.AddWithValue("@BIT_TAR", model.BitTar);

                await con.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
        }




        public async Task<int> GuncelleAsync(DonemGrupModel model)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("DONEMGRUP", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ISLEM", "U");
                cmd.Parameters.AddWithValue("@ID", model.ID);
                cmd.Parameters.AddWithValue("@YIL", model.DonemYili);
                cmd.Parameters.AddWithValue("@AY", (object)model.DonemAyi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SUBE", (object)model.DonemSubesi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DONEM_ADI", (object)model.DonemAdi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GRUP_ADI", (object)model.DonemGrubu ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BAS_TAR", model.BasTar);
                cmd.Parameters.AddWithValue("@BIT_TAR", model.BitTar);

                await con.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
        }

        

        

        public async Task<int> SilAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("DONEMGRUP", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ISLEM", "D");
                cmd.Parameters.AddWithValue("@ID", id);

                await connection.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
        }
    }
}
