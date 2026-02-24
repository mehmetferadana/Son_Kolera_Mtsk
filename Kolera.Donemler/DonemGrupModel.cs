using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kolera.Donemler
{
    public class DonemGrupModel
    {
        public int ID { get; set; }

        public int? DonemYili { get; set; }
        public string DonemAyi { get; set; }
        public string DonemSubesi { get; set; }

        public string DonemAdi { get; set; }
        public string DonemGrubu { get; set; }

        public DateTime? BasTar { get; set; }
        public DateTime? BitTar { get; set; }
    }
}
