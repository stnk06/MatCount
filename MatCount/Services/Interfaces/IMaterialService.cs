using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;

namespace MatCount.Services.Interfaces
{
    public interface IMaterialService
    {
        Task<IEnumerable<Material>> GetMaterialsAsync();
        Task AddMaterialAsync(Material material);
        Task UpdateMaterialAsync(Material material);
        Task DeleteMaterialAsync(int id);
    }
}