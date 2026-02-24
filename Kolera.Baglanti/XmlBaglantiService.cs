using System;
using System.IO;
using System.Xml.Serialization;

namespace Kolera.Baglanti
{
    public class XmlBaglantiService
    {
        public ServerAyarModel GetServerAyar(string xmlPath)
        {
            if (!File.Exists(xmlPath))
                throw new Exception("XML dosyası bulunamadı!");

            XmlSerializer serializer =
                new XmlSerializer(typeof(ServerAyarModel));

            using (FileStream fs = new FileStream(xmlPath, FileMode.Open))
            {
                ServerAyarModel model =
                    (ServerAyarModel)serializer.Deserialize(fs);

                if (model == null)
                    throw new Exception("XML deserialize edilemedi!");

                model.ConnectionString = BuildConnectionString(model);

                return model;
            }
        }

        // 🔹 XML Kaydetme
        public void SaveServerAyar(string xmlPath, ServerAyarModel model)
        {
            XmlSerializer serializer =
                new XmlSerializer(typeof(ServerAyarModel));

            using (FileStream fs = new FileStream(xmlPath, FileMode.Create))
            {
                serializer.Serialize(fs, model);
            }
        }

        private string BuildConnectionString(ServerAyarModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Sunucu))
                throw new Exception("Sunucu bilgisi boş!");

            if (string.IsNullOrWhiteSpace(model.VeritabaniAdi))
                throw new Exception("Veritabanı adı boş!");

            // 🔹 LocalDB
            if (model.BaglantiTuru == "AttachDbFilename")
            {
                string fullPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    model.VeritabaniAdi);

                return
                    $"Data Source={model.Sunucu};" +
                    $"AttachDbFilename={fullPath};" +
                    $"Integrated Security=True;" +
                    $"MultipleActiveResultSets=True;";
            }

            // 🔹 SQL Server
            return
                $"Data Source={model.Sunucu};" +
                $"Initial Catalog={model.VeritabaniAdi};" +
                $"User ID={model.KullaniciAdi};" +
                $"Password={model.Parola};" +
                $"TrustServerCertificate=True;";
        }
    }
}