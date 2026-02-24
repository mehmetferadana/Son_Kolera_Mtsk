using System;
using System.Data.SqlClient;
using System.Net.Http;
using System.Threading.Tasks;

namespace Kolera_Mtsk.Lisans
{
    public class LisansService
    {
        private readonly string _connectionString;
        private const string LisansUrl = "http://mehmetfer.com.tr/lisans.txt";

        public LisansService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new Exception("ConnectionString BOŞ!");
            _connectionString = connectionString;
        }

        public async Task<LisansModel> GetLisansFromWebAsync()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10);
                    string icerik = await client.GetStringAsync(LisansUrl);

                    if (string.IsNullOrWhiteSpace(icerik))
                        return null;

                    var satirlar = icerik.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var satir in satirlar)
                    {
                        if (satir.StartsWith("#")) continue;
                        var alanlar = satir.Split('|');
                        if (alanlar.Length < 6) continue;

                        DateTime bitis;
                        DateTime.TryParse(alanlar[2].Trim(), out bitis);

                        var lisans = new LisansModel
                        {
                            LisansKurum = alanlar[0].Trim(),
                            LisansNo = alanlar[1].Trim(),
                            ValidUntil = bitis,
                            ProgramAdi = alanlar[3].Trim(),
                            Versiyon = alanlar[4].Trim(),
                            Durum = (bitis >= DateTime.Now && alanlar[5].Trim().ToLower() == "active") ? "Aktif" : "Demo"
                        };

                        // DB'yi güncelle
                        await UpdateDbLisansAsync(lisans);

                        return lisans;
                    }
                }
            }
            catch
            {
                return null;
            }

            return null;
        }

        private async Task UpdateDbLisansAsync(LisansModel lisans)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    await con.OpenAsync();

                    string sql = @"

IF NOT EXISTS (SELECT 1 FROM KOLERA_LISANS)
BEGIN
    INSERT INTO KOLERA_LISANS
    (
        LISANS_KURUM_KODU,
        LISANS_NO,
        LISANS_BITIS_TARIHI,
        PROGRAM_VERSION
    )
    VALUES
    (
        @kurum,
        @no,
        @bitis,
        @version
    )
END
ELSE
BEGIN
    UPDATE KOLERA_LISANS
    SET
        LISANS_KURUM_KODU=@kurum,
        LISANS_NO=@no,
        LISANS_BITIS_TARIHI=@bitis,
        PROGRAM_VERSION=@version
END
";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@kurum", lisans.LisansKurum);
                        cmd.Parameters.AddWithValue("@no", lisans.LisansNo);
                        cmd.Parameters.AddWithValue("@bitis", lisans.ValidUntil);
                        cmd.Parameters.AddWithValue("@version", lisans.Versiyon);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch
            {
            }
        }
    }
    }
