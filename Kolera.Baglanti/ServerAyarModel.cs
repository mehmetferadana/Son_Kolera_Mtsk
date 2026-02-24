using System.Xml.Serialization;

namespace Kolera.Baglanti
{
    [XmlRoot("ServerAyarModel")]
    public class ServerAyarModel
    {
        public string Sunucu { get; set; }
        public string BaglantiTuru { get; set; }
        public string KullaniciAdi { get; set; }
        public string Parola { get; set; }
        public string VeritabaniAdi { get; set; }

        [XmlIgnore]
        public string ConnectionString { get; set; }
    }
}