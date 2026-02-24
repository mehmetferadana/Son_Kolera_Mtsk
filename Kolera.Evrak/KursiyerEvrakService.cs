using System;
using System.Data;
using System.Data.SqlClient;
using Kolera.Evrak.Models;

namespace Kolera.Evrak.Services
{
    public class KursiyerEvrakService
    {
        private readonly string _connectionString;

        public KursiyerEvrakService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // GET
        public KursiyerEvrak_Model GetKursiyerEvrak(int kursiyerId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = @"SELECT TOP 1 * FROM KURSIYER_EVRAK WHERE ID_KURSIYER = @id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", kursiyerId);
                    conn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new KursiyerEvrak_Model
                            {
                                ID_Kursiyer = kursiyerId,
                                EkskOgrBel = dr["EKSK_OGRNIM_BEL"]?.ToString() == "VAR",
                                EkskSaglik = dr["EKSK_SAGLIK"]?.ToString() == "VAR",
                                EkskSavcilik = dr["EKSK_SAVCILIK"]?.ToString() == "VAR",
                                EkskSozlesme = dr["EKSK_SOZLESME"]?.ToString() == "VAR",
                                EkskImza = dr["EKSK_IMZA"]?.ToString() == "VAR",

                                OgrBelgeTuru = dr["OGR_BEL_TURU"]?.ToString(),
                                OgrBelgeVerenKurum = dr["OGR_BEL_VEREN_KURUM"]?.ToString(),
                                OgrBelgeSayisi = dr["OGR_BEL_SAYISI"]?.ToString(),
                                OgrBelgeTarihi = dr["OGR_BEL_TARIHI"] != DBNull.Value ? (DateTime?)dr["OGR_BEL_TARIHI"] : null,

                                SaglikBelgeNo = dr["SAG_RAPOR_BELGENO"]?.ToString(),
                                SaglikBelgeTarihi = dr["SAG_RAPOR_TARIHI"] != DBNull.Value ? (DateTime?)dr["SAG_RAPOR_TARIHI"] : null,
                                SaglikBelverenKurum = dr["SAG_RAPOR_VEREN_KURUM"]?.ToString(),
                                SaglikBelReferans = dr["SAG_RAPOR_REFERANS"]?.ToString(),

                                SavcilikBelgeNo = dr["SAVCILIK_BEL_NO"]?.ToString(),
                                SavcilikBelgeTarihi = dr["SAVCILIK_BEL_TARIHI"] != DBNull.Value ? (DateTime?)dr["SAVCILIK_BEL_TARIHI"] : null,
                                SavcilikBelgeVerenKurum = dr["SAVCILIK_BEL_VEREN_KURUM"]?.ToString(),

                                ImgOgrBel = dr["IMG_OGRNIM_BEL"] as byte[],
                                ImgSaglik = dr["IMG_SAGLIK"] as byte[],
                                ImgSavcilik = dr["IMG_SAVCILIK"] as byte[],
                                ImgSozlesme_On = dr["IMG_SOZLESME_ON"] as byte[],
                                ImgSozlesme_Arka = dr["IMG_SOZLESME_ARKA"] as byte[],
                                ImgImza = dr["IMG_IMZA"] as byte[],
                            };
                        }
                        return null;
                    }
                }
            }
        }

        // UPSERT
        public bool UpsertKursiyerEvrak(KursiyerEvrak_Model evrak)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("UPSERT_KURSIYER_EVRAK", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Boolean alanlar
                cmd.Parameters.Add("@EkskOgrBel", SqlDbType.Char, 3).Value = evrak.EkskOgrBel ? "VAR" : "YOK";
                cmd.Parameters.Add("@EkskSaglik", SqlDbType.Char, 3).Value = evrak.EkskSaglik ? "VAR" : "YOK";
                cmd.Parameters.Add("@EkskSavcilik", SqlDbType.Char, 3).Value = evrak.EkskSavcilik ? "VAR" : "YOK";
                cmd.Parameters.Add("@EkskSozlesme", SqlDbType.Char, 3).Value = evrak.EkskSozlesme ? "VAR" : "YOK";
                cmd.Parameters.Add("@EkskImza", SqlDbType.Char, 3).Value = evrak.EkskImza ? "VAR" : "YOK";

                // ID
                cmd.Parameters.Add("@ID_Kursiyer", SqlDbType.Int).Value = evrak.ID_Kursiyer;

                // String alanlar
                cmd.Parameters.Add("@OgrBelgeTuru", SqlDbType.NVarChar, 50).Value = (object)evrak.OgrBelgeTuru ?? DBNull.Value;
                cmd.Parameters.Add("@OgrBelgeVerenKurum", SqlDbType.NVarChar, 100).Value = (object)evrak.OgrBelgeVerenKurum ?? DBNull.Value;
                cmd.Parameters.Add("@OgrBelgeSayisi", SqlDbType.NVarChar, 10).Value = (object)evrak.OgrBelgeSayisi ?? DBNull.Value;

                cmd.Parameters.Add("@SaglikBelgeNo", SqlDbType.NVarChar, 50).Value = (object)evrak.SaglikBelgeNo ?? DBNull.Value;
                cmd.Parameters.Add("@SaglikBelverenKurum", SqlDbType.NVarChar, 100).Value = (object)evrak.SaglikBelverenKurum ?? DBNull.Value;
                cmd.Parameters.Add("@SaglikBelReferans", SqlDbType.NVarChar, 50).Value = (object)evrak.SaglikBelReferans ?? DBNull.Value;

                cmd.Parameters.Add("@SavcilikBelgeNo", SqlDbType.NVarChar, 50).Value = (object)evrak.SavcilikBelgeNo ?? DBNull.Value;
                cmd.Parameters.Add("@SavcilikBelgeVerenKurum", SqlDbType.NVarChar, 100).Value = (object)evrak.SavcilikBelgeVerenKurum ?? DBNull.Value;

                // Tarihler
                cmd.Parameters.Add("@OgrBelgeTarihi", SqlDbType.DateTime).Value = evrak.OgrBelgeTarihi ?? (object)DBNull.Value;
                cmd.Parameters.Add("@SaglikBelgeTarihi", SqlDbType.DateTime).Value = evrak.SaglikBelgeTarihi ?? (object)DBNull.Value;
                cmd.Parameters.Add("@SavcilikBelgeTarihi", SqlDbType.DateTime).Value = evrak.SavcilikBelgeTarihi ?? (object)DBNull.Value;

                // Resimler
                cmd.Parameters.Add("@ImgOgrBel", SqlDbType.VarBinary, -1).Value = (object)evrak.ImgOgrBel ?? DBNull.Value;
                cmd.Parameters.Add("@ImgSaglik", SqlDbType.VarBinary, -1).Value = (object)evrak.ImgSaglik ?? DBNull.Value;
                cmd.Parameters.Add("@ImgSavcilik", SqlDbType.VarBinary, -1).Value = (object)evrak.ImgSavcilik ?? DBNull.Value;
                cmd.Parameters.Add("@ImgSozlesme_On", SqlDbType.VarBinary, -1).Value = (object)evrak.ImgSozlesme_On ?? DBNull.Value;
                cmd.Parameters.Add("@ImgSozlesme_Arka", SqlDbType.VarBinary, -1).Value = (object)evrak.ImgSozlesme_Arka ?? DBNull.Value;
                cmd.Parameters.Add("@ImgImza", SqlDbType.VarBinary, -1).Value = (object)evrak.ImgImza ?? DBNull.Value;

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
