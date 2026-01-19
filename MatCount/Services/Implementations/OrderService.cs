using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly DbConnectionFactory _connectionFactory;

        public OrderService(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = (SqlConnection)_connectionFactory.CreateConnection();
            await connection.OpenAsync();
            return connection;
        }

        public async Task<IEnumerable<Order>> GetOrdersAsync()
        {
            var orders = new List<Order>();
            using var connection = await GetConnectionAsync();

            // Добавлено поле IsCancelled
            string sql = @"
                SELECT o.Code, o.Date, o.MarketPlaceId, o.Execution, o.IsCancelled, m.Name AS MarketPlaceName
                FROM Orders o
                JOIN MarketPlace m ON o.MarketPlaceId = m.Id";

            using var command = new SqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                orders.Add(new Order
                {
                    Code = reader.GetInt32(0),
                    Date = reader.GetDateTime(1),
                    MarketPlaceId = reader.GetInt32(2),
                    Execution = reader.GetBoolean(3),
                    IsCancelled = reader.GetBoolean(4),
                    MarketPlaceName = reader.GetString(5)
                });
            }
            return orders;
        }

        public async Task AddOrderAsync(Order order)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Orders (Date, MarketPlaceId, Execution, IsCancelled) VALUES (@Date, @MarketPlaceId, @Execution, 0)", connection);
            command.Parameters.AddWithValue("@Date", order.Date);
            command.Parameters.AddWithValue("@MarketPlaceId", order.MarketPlaceId);
            command.Parameters.AddWithValue("@Execution", order.Execution);
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateOrderAsync(Order order)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("UPDATE Orders SET Date = @Date, MarketPlaceId = @MarketPlaceId WHERE Code = @Code", connection);
            command.Parameters.AddWithValue("@Date", order.Date);
            command.Parameters.AddWithValue("@MarketPlaceId", order.MarketPlaceId);
            command.Parameters.AddWithValue("@Code", order.Code);
            await command.ExecuteNonQueryAsync();
        }

        public async Task CompleteOrderAsync(int code)
        {
            using var connection = await GetConnectionAsync();
            // Нельзя выполнить отмененный заказ
            using var command = new SqlCommand("UPDATE Orders SET Execution = 1 WHERE Code = @Code AND IsCancelled = 0", connection);
            command.Parameters.AddWithValue("@Code", code);
            await command.ExecuteNonQueryAsync();
        }

        public async Task CancelOrderAsync(int code)
        {
            using var connection = await GetConnectionAsync();
            // Отмена заказа. Если он был выполнен, Execution сбрасывается? 
            // Обычно отмена блокирует все. Ставим IsCancelled=1.
            using var command = new SqlCommand("UPDATE Orders SET IsCancelled = 1 WHERE Code = @Code", connection);
            command.Parameters.AddWithValue("@Code", code);
            await command.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<Position>> GetPositionsByOrderAsync(int orderCode)
        {
            var list = new List<Position>();
            using var connection = await GetConnectionAsync();

            string sql = @"
                SELECT pos.Id, pos.OrderCode, pos.ProductId, prod.Name AS ProductName
                FROM Positions pos
                JOIN Product prod ON pos.ProductId = prod.Id
                WHERE pos.OrderCode = @OrderCode";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@OrderCode", orderCode);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Position
                {
                    Id = reader.GetInt32(0),
                    OrderCode = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    ProductName = reader.GetString(3)
                });
            }
            return list;
        }

        public async Task AddPositionAsync(Position position)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Positions (OrderCode, ProductId) VALUES (@OrderCode, @ProductId)", connection);
            command.Parameters.AddWithValue("@OrderCode", position.OrderCode);
            command.Parameters.AddWithValue("@ProductId", position.ProductId);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeletePositionAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM Positions WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }
    }
}