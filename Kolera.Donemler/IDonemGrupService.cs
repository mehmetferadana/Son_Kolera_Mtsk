using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kolera.Donemler
{
    public interface IDonemGrupService
    {
        Task<List<DonemGrupModel>> ListeAsync();
        Task<int> EkleAsync(DonemGrupModel model);
        Task<int> GuncelleAsync(DonemGrupModel model);
        Task<int> SilAsync(int id);
    }
}
