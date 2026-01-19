using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;

namespace MatCount.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync();
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);

        Task<IEnumerable<Ingredient>> GetIngredientsByProductAsync(int productId);
        Task AddIngredientAsync(Ingredient ingredient);
        Task DeleteIngredientAsync(int id);
    }
}