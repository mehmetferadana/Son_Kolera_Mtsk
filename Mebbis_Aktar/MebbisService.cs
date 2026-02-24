using System;
using System.Data;
using System.Data.SqlClient;
using Mebbis_Aktar;

namespace Mebbis_Aktar.Services
{
    public class MebbisService
    {
        private readonly string _connectionString;

        public MebbisService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Seçili kursiyer bilgilerini getirir
        public MebbisModel GetKursiyer(int idKursiyer)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.Mebbis_aktar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID_KURSIYER", idKursiyer);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.HasRows) return null;
                    reader.Read();

                    return new MebbisModel
                    {
                        Id_Kursiyer = idKursiyer,
                        ADI = reader["ADI"].ToString(),
                        SOYADI = reader["SOYADI"].ToString(),
                        TC_NO = reader["TC_NO"].ToString(),
                        ADAY_NO = reader["ADAY_NO"].ToString(),
                        SERTIFIKA_SINIFI = reader["SERTIFIKA_SINIFI"].ToString(),
                         GSM_1 = reader["GSM_1"].ToString(),
                        Foto = reader["RESIM"] != DBNull.Value ? (byte[])reader["RESIM"] : null,

                        OgrBelImg = reader["OGRNIM_BEL_IMG"] != DBNull.Value ? (byte[])reader["OGRNIM_BEL_IMG"] : null,
                        SaglikImg = reader["SAGLIK_IMG"] != DBNull.Value ? (byte[])reader["SAGLIK_IMG"] : null,
                        SavcilikImg = reader["SAVCILIK_IMG"] != DBNull.Value ? (byte[])reader["SAVCILIK_IMG"] : null,
                        SozlesmeOnImg = reader["SOZLESME_ON_IMG"] != DBNull.Value ? (byte[])reader["SOZLESME_ON_IMG"] : null,
                        SozlesmeArkaImg = reader["SOZLESME_ARKA_IMG"] != DBNull.Value ? (byte[])reader["SOZLESME_ARKA_IMG"] : null,

                        YabanciDil = reader["YABANCI_DIL"].ToString(),
                        OgrBelTuru = reader["OGR_BEL_TURU"].ToString(),
                        OgrBelVerenKurum = reader["OGR_BEL_VEREN_KURUM"].ToString(),
                        OgrBelTarihi = reader["OGR_BEL_TARIHI"] as DateTime?,
                        OgrBelSayisi = reader["OGR_BEL_SAYISI"].ToString(),
                        SagRaporVerenKurum = reader["SAG_RAPOR_VEREN_KURUM"].ToString(),
                        SagRaporTarihi = reader["SAG_RAPOR_TARIHI"] as DateTime?,
                        SagRaporBelgeNo = reader["SAG_RAPOR_BELGENO"].ToString(),
                        SavcilikBelVerenKurum = reader["SAVCILIK_BEL_VEREN_KURUM"].ToString(),
                        SavcilikBelTarihi = reader["SAVCILIK_BEL_TARIHI"] as DateTime?,
                        SavcilikBelNo = reader["SAVCILIK_BEL_NO"].ToString()
                    };
                }
            }
        }

        // Seçilen döneme göre kursiyerleri getirir
        public DataTable GetKursiyerByDonemId(int donemId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT ID AS ID_KURSIYER, ADI, SOYADI, ADAY_NO, SERTIFIKA_SINIFI " +
                "FROM KURSIYER " +
                "WHERE ID_GRUP_KARTI = @DONEM_ID",
                conn))
            {
                cmd.Parameters.AddWithValue("@DONEM_ID", donemId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    conn.Open();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Tüm dönemleri view üzerinden getirir
        public DataTable GetDonemler()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.DONEMLER", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private bool EvrakBool(object value)
        {
            if (value == null || value == DBNull.Value) return false;
            string v = value.ToString().Trim().ToUpper();
            return v == "E" || v == "1" || v == "TRUE";
        }
    }
}
