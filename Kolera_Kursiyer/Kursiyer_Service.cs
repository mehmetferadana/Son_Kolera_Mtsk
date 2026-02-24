using Kolera_Kursiyer;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
 

namespace Kolera_Kursiyer.Services
{
    public class KursiyerService
    {
        private readonly string _connectionString;

        public KursiyerService(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Insert veya Update işlemini yapar.
        /// ID boş veya 0 ise Insert, dolu ise Update yapar.
        /// </summary>
        /// 
        public async Task<int> SaveKursiyerAsync(Kursiyer_Model model)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("PROSEDUR_KURSIYER", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", model.ID == 0 ? (object)DBNull.Value : model.ID);
                cmd.Parameters.AddWithValue("@ADI", model.ADI ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SOYADI", model.SOYADI ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TC_NO", model.TC_NO ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@GSM_1", model.GSM_1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@GSM_2", model.GSM_2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@KIM_BABA_ADI", model.KIM_BABA_ADI ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@KIM_ANA_ADI", model.KIM_ANA_ADI ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@KIM_DOGUM_YERI", model.KIM_DOGUM_YERI ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@EV_ADRESI", model.EV_ADRESI ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ADAY_NO", model.ADAY_NO != 0 ? model.ADAY_NO : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SARI_NOTLAR", model.SARI_NOTLAR ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DOGUM_TARIHI", model.DOGUM_TARIHI);
                cmd.Parameters.AddWithValue("@KAYIT_TARIHI", model.KAYIT_TARIHI);
                cmd.Parameters.AddWithValue("@RESIM", model.RESIM ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_GRUP_KARTI", model.ID_GRUP_KARTI);
                cmd.Parameters.AddWithValue("@SERTIFIKA_SINIFI", model.SERTIFIKA_SINIFI ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ONCE_SERT_SINIFI", model.ONCE_SERT_SINIFI ?? (object)DBNull.Value);


                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
        }
        public async Task<int> KursiyerEkleAsync(Kursiyer_Model model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("KURSIYER_EKLE", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Kimlik
                cmd.Parameters.AddWithValue("@ADI", model.ADI);
                cmd.Parameters.AddWithValue("@SOYADI", model.SOYADI);
                cmd.Parameters.AddWithValue("@TC_NO", (object)model.TC_NO ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@KIM_KAYIT_NO", (object)model.KIM_KAYIT_NO ?? DBNull.Value);

                // Telefon / adres
                cmd.Parameters.AddWithValue("@GSM_1", (object)model.GSM_1 ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GSM_2", (object)model.GSM_2 ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EV_TELEFON", (object)model.EV_TELEFON ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@KIM_BABA_ADI", (object)model.KIM_BABA_ADI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@KIM_ANA_ADI", (object)model.KIM_ANA_ADI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@KIM_DOGUM_YERI", (object)model.KIM_DOGUM_YERI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EV_ADRESI", (object)model.EV_ADRESI ?? DBNull.Value);

                // Eğitim
                cmd.Parameters.AddWithValue("@ADAY_NO", model.ADAY_NO);
                cmd.Parameters.AddWithValue("@SARI_NOTLAR", (object)model.SARI_NOTLAR ?? DBNull.Value);

                // Tarihler
                cmd.Parameters.AddWithValue("@DOGUM_TARIHI", model.DOGUM_TARIHI);
                cmd.Parameters.AddWithValue("@KAYIT_TARIHI", model.KAYIT_TARIHI);

                // Diğer
                cmd.Parameters.AddWithValue("@RESIM", (object)model.RESIM ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_GRUP_KARTI", model.ID_GRUP_KARTI);
                cmd.Parameters.AddWithValue("@SERTIFIKA_SINIFI", model.SERTIFIKA_SINIFI);
                cmd.Parameters.AddWithValue("@ONCE_SERT_SINIFI", (object)model.ONCE_SERT_SINIFI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ONCE_SERT_BELGESAYI", (object)model.ONCE_SERT_BELGESAYI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@KURSIYER_DURUMU", model.KURSIYER_DURUMU);

                await conn.OpenAsync();

                // SP sonunda SELECT SCOPE_IDENTITY() olduğu için
                var result = await cmd.ExecuteScalarAsync();
                return result == null ? 0 : Convert.ToInt32(result);
            }
        }

        /// <summary>
        /// Kursiyeri siler.
        /// </summary>
        public async Task DeleteKursiyerAsync(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("DELETE FROM KURSIYER WHERE ID=@ID", conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
