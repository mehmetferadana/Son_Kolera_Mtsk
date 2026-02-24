using System.Collections.Generic;
using System.Threading.Tasks;
using Kolera.Direksiyonsinavi.Hazirla;

namespace Kolera.Direksiyonsinavi.Hazirla.Interfaces
{
    public interface IDireksiyonSinavService
    {
        Task<List<DireksiyonSinavModel>> ListeAsync(int sinavId);
        Task<int> EkleAsync(int sinavId, int kursiyerId);
        Task<int> GuncelleAsync(DireksiyonSinavModel model);
        Task<int> SilAsync(int id);
    }
}
