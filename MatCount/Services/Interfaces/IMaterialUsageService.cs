using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;

namespace MatCount.Services.Interfaces
{
    public interface IMaterialUsageService
    {
        Task<IEnumerable<MaterialUsing>> GetMaterialUsagesAsync();
        Task AddMaterialUsageAsync(MaterialUsing usage);
        Task DeleteMaterialUsageAsync(int id);
    }
}