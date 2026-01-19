using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;

namespace MatCount.Services.Interfaces
{
    public interface IDictionaryService
    {
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task AddCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);

        Task<IEnumerable<Unit>> GetUnitsAsync();
        Task AddUnitAsync(Unit unit);
        Task DeleteUnitAsync(int id);

        Task<IEnumerable<Color>> GetColorsAsync();
        Task AddColorAsync(Color color);
        Task DeleteColorAsync(int id);

        // Маркетплейсы
        Task<IEnumerable<MarketPlace>> GetMarketPlacesAsync();
        Task AddMarketPlaceAsync(MarketPlace marketPlace);
        Task DeleteMarketPlaceAsync(int id);
    }
}