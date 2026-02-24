using Kolera.Arama;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Kolera.Arama.Services
{
    public class AramaService
    {
        private readonly string _connectionString;

        public AramaService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // 🔹 Tüm kursiyerler TOP 200
        public async Task<DataTable> GetAllKursiyerAsync()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(@"
                SELECT TOP 200
                    K.ID,
                    K.KAYIT_TARIHI,
                    K.TC_NO,
                    K.ADI,
                    K.SOYADI,
                    K.ONCE_SERT_SINIFI,
                    K.SERTIFIKA_SINIFI,
                    ISNULL(GK.DONEM_ADI,'') AS DONEM,
                    K.KIM_BABA_ADI,
                    K.KIM_ANA_ADI,
                    K.GSM_1,
                    K.SARI_NOTLAR,
 
                    K.TOPLAM_BORC
                FROM KURSIYER K
                LEFT JOIN GRUP_KARTI GK ON K.ID_GRUP_KARTI = GK.ID
                ORDER BY K.KAYIT_TARIHI DESC", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                await Task.Run(() => da.Fill(dt));
            }
            return dt;
        }

        // 🔹 Arama: Ad + Soyad birleşik ve TC_NO
        public async Task<DataTable> SearchKursiyerAsync(string keyword)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(@"
                SELECT TOP 200
                    K.ID,
                    K.KAYIT_TARIHI,
                    K.TC_NO,
                    K.ADI,
                    K.SOYADI,
                    K.ONCE_SERT_SINIFI,
                    K.SERTIFIKA_SINIFI,
                    ISNULL(GK.DONEM_ADI,'') AS DONEM,
                    K.KIM_BABA_ADI,
                    K.KIM_ANA_ADI,
                    K.GSM_1,
                    K.GSM_2,

                    K.SARI_NOTLAR,
                    K.TOPLAM_BORC
                FROM KURSIYER K
                LEFT JOIN GRUP_KARTI GK ON K.ID_GRUP_KARTI = GK.ID
                WHERE UPPER(K.ADI) + ' ' + UPPER(K.SOYADI) LIKE UPPER(@kw)
                   OR K.TC_NO LIKE @kw
                ORDER BY K.KAYIT_TARIHI DESC", conn))
            {
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                using (var da = new SqlDataAdapter(cmd))
                {
                    await Task.Run(() => da.Fill(dt));
                }
            }
            return dt;
        }

        // 🔹 Kursiyer resmi
        public async Task<byte[]> GetKursiyerResimByIdAsync(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT RESIM FROM KURSIYER WHERE ID=@ID", conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return (result != null && result != DBNull.Value) ? (byte[])result : null;
            }
        }

        // 🔹 Tek kursiyer by ID (tüm alanlar)
        public async Task<Arama_Model> GetKursiyerByIdAsync(int id)
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(@"
                SELECT *
                FROM KURSIYER
                WHERE ID = @ID", conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                using (var da = new SqlDataAdapter(cmd))
                {
                    await Task.Run(() => da.Fill(dt));
                }
            }

            return dt.Rows.Count > 0 ? AramaMapper.Map(dt.Rows[0]) : null;
        }
        public async Task<bool> SaveKursiyerAsync(Arama_Model model, char islemTipi = 'U')
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.PROSEDUR_KURSIYER", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ISLEM_TIPI", islemTipi);
                cmd.Parameters.AddWithValue("@ID", model.ID);
                cmd.Parameters.AddWithValue("@ADI", model.ADI ?? "");
                cmd.Parameters.AddWithValue("@SOYADI", model.SOYADI ?? "");
                cmd.Parameters.AddWithValue("@TC_NO", model.TC_NO ?? "");
                cmd.Parameters.AddWithValue("@KIM_KAYIT_NO", model.KIM_KAYIT_NO ?? "");
                cmd.Parameters.AddWithValue("@GSM_1", model.GSM_1 ?? "");
                cmd.Parameters.AddWithValue("@GSM_2", model.GSM_2 ?? "");
                cmd.Parameters.AddWithValue("@EV_TELEFON", model.EV_TELEFON ?? "");
                cmd.Parameters.AddWithValue("@KIM_BABA_ADI", model.KIM_BABA_ADI ?? "");
                cmd.Parameters.AddWithValue("@KIM_ANA_ADI", model.KIM_ANA_ADI ?? "");
                cmd.Parameters.AddWithValue("@KIM_DOGUM_YERI", model.KIM_DOGUM_YERI ?? "");
                cmd.Parameters.AddWithValue("@EV_ADRESI", model.EV_ADRESI ?? "");
                cmd.Parameters.AddWithValue("@ADAY_NO", model.ADAY_NO);
                cmd.Parameters.AddWithValue("@SARI_NOTLAR", model.SARI_NOTLAR ?? "");
                cmd.Parameters.AddWithValue("@DOGUM_TARIHI", (object)model.DOGUM_TARIHI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@KAYIT_TARIHI", (object)model.KAYIT_TARIHI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RESIM", (object)model.RESIM ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_GRUP_KARTI", model.ID_GRUP_KARTI);
                cmd.Parameters.AddWithValue("@SERTIFIKA_SINIFI", model.SERTIFIKA_SINIFI ?? "");
                cmd.Parameters.AddWithValue("@ONCE_SERT_SINIFI", model.ONCE_SERT_SINIFI ?? "");
                cmd.Parameters.AddWithValue("@ONCE_SERT_BELGESAYI", model.ONCE_SERT_BELGESAYI ?? "");
                cmd.Parameters.AddWithValue("@KURSIYER_DURUMU", model.KURSIYER_DURUMU);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return true; // 🔥 OLAY BU
            }
        }
    }

    }

    // 🔹 Save (Insert / Update) tüm alanlar prosedür üzerinden




   