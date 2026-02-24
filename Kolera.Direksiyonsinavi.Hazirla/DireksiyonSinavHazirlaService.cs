using Kolera.Direksiyonsinavi.Hazirla;
using Kolera.Direksiyonsinavi.Hazirla.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

public class DireksiyonSinavHazirlaService : IDireksiyonSinavService
{
    private readonly string _connectionString;

    public DireksiyonSinavHazirlaService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<DireksiyonSinavModel>> ListeAsync(int sinavId)
    {
        var list = new List<DireksiyonSinavModel>();

        using (var con = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand("DIREKSIYON_SINAV_HAZIRLA", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ISLEM", "L");
            cmd.Parameters.AddWithValue("@SINAV_ID", sinavId);

            await con.OpenAsync();
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    list.Add(new DireksiyonSinavModel
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        TC = reader["TC_NO"].ToString(),
                        Adi = reader["ADI"].ToString(),
                        Soyadi = reader["SOYADI"].ToString(),
                        Sinif = reader["SERTIFIKA_SINIFI"].ToString(),
                        Hak = Convert.ToInt32(reader["DIR_HAK"]),
                        PersonelId = Convert.ToInt32(reader["ID_PERSONEL"]),
                        AracId = Convert.ToInt32(reader["ID_ARAC"]),
                        Saat = reader["RANDEVU_SAATI"].ToString().Trim()
                    });

                }
            }
        }

        return list;
    }

    public async Task<int> AdayEkleAsync(int sinavId, int kursiyerId)
    {
        using (var con = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand("DIREKSIYON_SINAV_HAZIRLA", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ISLEM", "E");
            cmd.Parameters.AddWithValue("@SINAV_ID", sinavId);
            cmd.Parameters.AddWithValue("@KURSIYER_ID", kursiyerId);

            await con.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();

            if (result == null)
                return 0;

            int id = 0;
            int.TryParse(result.ToString(), out id);

            return id;
        }
    }

    public async Task<int> SilAsync(int id)
    {
        using (var con = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand("DIREKSIYON_SINAV_HAZIRLA", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ISLEM", "D");
            cmd.Parameters.AddWithValue("@ID", id);

            await con.OpenAsync();
            var sonuc = await cmd.ExecuteScalarAsync();

            return sonuc == null ? 0 : Convert.ToInt32(sonuc);
        }
    }





    // INTERFACE için gerekli metot
    public async Task<int> EkleAsync(int sinavId, int kursiyerId)
    {
        return await AdayEkleAsync(sinavId, kursiyerId);
    }

    public async Task<int> GuncelleAsync(DireksiyonSinavModel model)
    {
        if (model.ID <= 0)
            return 0;

        using (var con = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand("DIREKSIYON_SINAV_HAZIRLA", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ISLEM", "G");
            cmd.Parameters.AddWithValue("@ID", model.ID);
            cmd.Parameters.AddWithValue("@PERSONEL_ID", model.PersonelId);
            cmd.Parameters.AddWithValue("@ARAC_ID", model.AracId);
            cmd.Parameters.AddWithValue("@SAAT", model.Saat ?? "");

            await con.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();

            // Güvenli dönüş
            if (result == null)
                return 0;

            int etkilen = 0;
            int.TryParse(result.ToString(), out etkilen);

            return etkilen;
        }
    }

}

