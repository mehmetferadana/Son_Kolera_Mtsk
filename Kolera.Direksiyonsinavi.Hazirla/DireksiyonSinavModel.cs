using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kolera.Direksiyonsinavi.Hazirla
{
    public class DireksiyonSinavModel
    {
        public int ID { get; set; }
        public int SinavId { get; set; }
        public int KursiyerId { get; set; }
        public int PersonelId { get; set; }
        public int AracId { get; set; }
        public string Saat { get; set; }

        public string TC { get; set; }
        public string Adi { get; set; }
        public string Soyadi { get; set; }
        public string Sinif { get; set; }
        public int Hak { get; set; }
    }
}
