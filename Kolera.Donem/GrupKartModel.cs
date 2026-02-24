using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kolera.Donem
{
    public class GrupKartModel
    {
        public int ID { get; set; } = 0;           // Güncelleme / silme için
        public int DonemYili { get; set; }         // YIL
        public string DonemAyi { get; set; }       // AY
        public string DonemSubesi { get; set; }    // ŞUBE
        public string DonemAdi { get; set; }       // Dönem Adı
        public string DonemGrubu { get; set; }     // Grup Adı
        public DateTime Baslangic { get; set; }    // Başlangıç Tarihi
        public DateTime Bitis { get; set; }        // Bitiş Tarihi
        public string IslemTipi { get; set; }      // "INSERT", "UPDATE", "DELETE"
        

        public override string ToString()
        {
            return DonemAdi; // 👈 ComboBox’ta görünen
        }
    }
}
