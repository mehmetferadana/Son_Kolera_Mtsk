using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kolera_Kursiyer
{
    public class Kursiyer_Model  
    {
        public int ID { get; set; } = 0;
        public string ADI { get; set; }
        public string SOYADI { get; set; }
        public string TC_NO { get; set; }
        public string GSM_1 { get; set; }
        public string GSM_2 { get; set; }
        public string KIM_BABA_ADI { get; set; }
        public string KIM_ANA_ADI { get; set; }
        public string KIM_DOGUM_YERI { get; set; }
        public string EV_ADRESI { get; set; }
        public int ADAY_NO { get; set; }
        public string SARI_NOTLAR { get; set; }
        public DateTime DOGUM_TARIHI { get; set; }
        public DateTime KAYIT_TARIHI { get; set; }
        public byte[] RESIM { get; set; }
        public int ID_GRUP_KARTI { get; set; }
        public string SERTIFIKA_SINIFI { get; set; }
        public string ONCE_SERT_SINIFI { get; set; }
        public int KURSIYER_DURUMU { get; set; }
        
        public string ONCE_SERT_BELGESAYI { get; set; }   // yeni
        

        public string KIM_KAYIT_NO { get; set; }   // yeni
        public string EV_TELEFON { get; set; }
    }
}

