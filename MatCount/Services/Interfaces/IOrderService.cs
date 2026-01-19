using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;

namespace MatCount.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetOrdersAsync();
        Task AddOrderAsync(Order order);
        Task UpdateOrderAsync(Order order);
        Task CompleteOrderAsync(int code);
        Task CancelOrderAsync(int code);

        Task<IEnumerable<Position>> GetPositionsByOrderAsync(int orderCode);
        Task AddPositionAsync(Position position);
        Task DeletePositionAsync(int id);
    }
}