using Kolera.SINAVLAR.Models;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Kolera.SINAVLAR.Services
{
    public class DireksiyonSinavService
    {
        private readonly string _cs;

        public DireksiyonSinavService(string connectionString)
        {
            _cs = connectionString;
        }

        // KURSIYERE AİT DİREKSİYON SINAVLARI
        public async Task<List<DireksiyonSinav_Model>> GetKursiyerDireksiyonSinavlariAsync(int kursiyerId)
        {
            var list = new List<DireksiyonSinav_Model>();

            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(@"
                SELECT
                    d.ID,
                    d.ID_SINAV_TARIHI,
                    d.ID_KURSIYER,
                    k.TC_NO,
                    k.ADI,
                    k.SOYADI,
                    d.DIR_HAK,
                    ISNULL(d.RANDEVU_SAATI,'') AS RANDEVU_SAATI,
                    ISNULL(d.DIR_DURUM,'') AS DIR_DURUM
                FROM SINAV_LISTE_DIREKSIYON d
                INNER JOIN KURSIYER k ON k.ID = d.ID_KURSIYER
                WHERE d.ID_KURSIYER = @id
                ORDER BY d.ID DESC", con))
            {
                cmd.Parameters.AddWithValue("@id", kursiyerId);

                await con.OpenAsync();
                using (var rd = await cmd.ExecuteReaderAsync())
                {
                    while (await rd.ReadAsync())
                    {
                        list.Add(new DireksiyonSinav_Model
                        {
                            ID = rd.GetInt32(0),
                            ID_SINAV_TARIHI = rd.GetInt32(1),
                            ID_KURSIYER = rd.GetInt32(2),
                            TC_NO = rd.GetString(3),
                            ADI = rd.GetString(4),
                            SOYADI = rd.GetString(5),
                            DIR_HAK = rd.GetInt32(6),
                            RANDEVU_SAATI = rd.GetString(7),
                            DIR_DURUM = rd.GetString(8)
                        });
                    }
                }
            }

            return list;
        }
        public async Task<DataTable> GetDireksiyonSinavAsync(int kursiyerId)
        {
            DataTable dt = new DataTable();

            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("PROSEDUR_DIREKSIYONSINAVI", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID_KURSIYER", kursiyerId);

                await con.OpenAsync();
                using (var rd = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(rd);
                }
            }

            return dt;
        }


    }
}
