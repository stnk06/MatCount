using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ProductService(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = (SqlConnection)_connectionFactory.CreateConnection();
            await connection.OpenAsync();
            return connection;
        }

        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            var products = new List<Product>();
            using var connection = await GetConnectionAsync();

            // JOIN для категорий и цветов
            string sql = @"
                SELECT 
                    p.Id, p.Article, p.ColorId, p.CategoryId, p.Name, p.Description,
                    c.Name AS CategoryName,
                    col.Name AS ColorName
                FROM Product p
                JOIN Category c ON p.CategoryId = c.Id
                JOIN Color col ON p.ColorId = col.Id";

            using var command = new SqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Article = reader.GetString(1),
                    ColorId = reader.GetInt32(2),
                    CategoryId = reader.GetInt32(3),
                    Name = reader.GetString(4),
                    Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                    CategoryName = reader.GetString(6),
                    ColorName = reader.GetString(7)
                });
            }
            return products;
        }

        public async Task AddProductAsync(Product product)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Product (Article, ColorId, CategoryId, Name, Description) VALUES (@Article, @ColorId, @CategoryId, @Name, @Description)", connection);
            command.Parameters.AddWithValue("@Article", product.Article);
            command.Parameters.AddWithValue("@ColorId", product.ColorId);
            command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Description", (object?)product.Description ?? DBNull.Value);
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateProductAsync(Product product)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("UPDATE Product SET Article = @Article, ColorId = @ColorId, CategoryId = @CategoryId, Name = @Name, Description = @Description WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Article", product.Article);
            command.Parameters.AddWithValue("@ColorId", product.ColorId);
            command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Description", (object?)product.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@Id", product.Id);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM Product WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<Ingredient>> GetIngredientsByProductAsync(int productId)
        {
            var list = new List<Ingredient>();
            using var connection = await GetConnectionAsync();

            // JOIN с таблицей Materials для получения названия материала
            string sql = @"
                SELECT i.Id, i.ProductId, i.MaterialId, i.Quantity, m.Name AS MaterialName
                FROM Ingredients i
                JOIN Materials m ON i.MaterialId = m.Id
                WHERE i.ProductId = @ProductId";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@ProductId", productId);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Ingredient
                {
                    Id = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    MaterialId = reader.GetInt32(2),
                    Quantity = reader.GetInt32(3),
                    MaterialName = reader.GetString(4)
                });
            }
            return list;
        }

        public async Task AddIngredientAsync(Ingredient ingredient)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Ingredients (ProductId, MaterialId, Quantity) VALUES (@ProductId, @MaterialId, @Quantity)", connection);
            command.Parameters.AddWithValue("@ProductId", ingredient.ProductId);
            command.Parameters.AddWithValue("@MaterialId", ingredient.MaterialId);
            command.Parameters.AddWithValue("@Quantity", ingredient.Quantity);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteIngredientAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM Ingredients WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }
    }
}