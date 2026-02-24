using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 
    namespace Kolera.SINAVLAR.Models
    {
        public class DireksiyonSinav_Model
        {
            public int ID { get; set; }
            public int ID_SINAV_TARIHI { get; set; }
            public int ID_KURSIYER { get; set; }

            public string TC_NO { get; set; }
            public string ADI { get; set; }
            public string SOYADI { get; set; }

            public int DIR_HAK { get; set; }
            public string DIR_NOT { get; set; }
            public string DIR_DURUM { get; set; }

            public string RANDEVU_SAATI { get; set; }
            public string DIR_PERSONEL { get; set; }
            public string DIR_ARAC { get; set; }

            public decimal DIR_HARC_TUTARI { get; set; }
            public decimal BORC_BAKIYE { get; set; }
        }
    }


