using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kolera.Evrak.Models
{
    public class KursiyerEvrak_Model
    {
        public int ID_Kursiyer { get; set; }

        // Boolean alanlar
        public bool EkskOgrBel { get; set; }
        public bool EkskSaglik { get; set; }
        public bool EkskSavcilik { get; set; }
        public bool EkskSozlesme { get; set; }
        public bool EkskImza { get; set; }

        // String alanlar
        public string OgrBelgeTuru { get; set; }
        public string OgrBelgeVerenKurum { get; set; }
        public string OgrBelgeSayisi { get; set; }

        public string SaglikBelgeNo { get; set; }
        public string SaglikBelverenKurum { get; set; }
        public string SaglikBelReferans { get; set; }

        public string SavcilikBelgeNo { get; set; }
        public string SavcilikBelgeVerenKurum { get; set; }

        // Tarihler
        public DateTime? OgrBelgeTarihi { get; set; }
        public DateTime? SaglikBelgeTarihi { get; set; }
        public DateTime? SavcilikBelgeTarihi { get; set; }

        // Resimler
        public byte[] ImgOgrBel { get; set; }
        public byte[] ImgSaglik { get; set; }
        public byte[] ImgSavcilik { get; set; }
        public byte[] ImgSozlesme_On { get; set; }
        public byte[] ImgSozlesme_Arka { get; set; }
        public byte[] ImgImza { get; set; }
    }
}
