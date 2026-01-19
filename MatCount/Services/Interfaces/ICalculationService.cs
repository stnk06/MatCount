using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;

namespace MatCount.Services.Interfaces
{
    public interface ICalculationService
    {
        Task<IEnumerable<DeficitItem>> CalculateDeficitAsync();
    }
}