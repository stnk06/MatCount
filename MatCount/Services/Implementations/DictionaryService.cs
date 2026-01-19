using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class DictionaryService : IDictionaryService
    {
        private readonly DbConnectionFactory _connectionFactory;

        public DictionaryService(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = (SqlConnection)_connectionFactory.CreateConnection();
            await connection.OpenAsync();
            return connection;
        }

        // --- Categories ---
        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            var list = new List<Category>();
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("SELECT Id, Name, Description FROM Category", connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2)
                });
            }
            return list;
        }

        public async Task AddCategoryAsync(Category category)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Category (Name, Description) VALUES (@Name, @Description)", connection);
            command.Parameters.AddWithValue("@Name", category.Name);
            command.Parameters.AddWithValue("@Description", (object?)category.Description ?? DBNull.Value);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM Category WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }

        // --- Units ---
        public async Task<IEnumerable<Unit>> GetUnitsAsync()
        {
            var list = new List<Unit>();
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("SELECT Id, Name FROM Unit", connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Unit
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }
            return list;
        }

        public async Task AddUnitAsync(Unit unit)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Unit (Name) VALUES (@Name)", connection);
            command.Parameters.AddWithValue("@Name", unit.Name);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteUnitAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM Unit WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }

        // --- Colors ---
        public async Task<IEnumerable<Color>> GetColorsAsync()
        {
            var list = new List<Color>();
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("SELECT Id, Name FROM Color", connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Color
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }
            return list;
        }

        public async Task AddColorAsync(Color color)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Color (Name) VALUES (@Name)", connection);
            command.Parameters.AddWithValue("@Name", color.Name);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteColorAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM Color WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }

        // --- MarketPlaces ---
        public async Task<IEnumerable<MarketPlace>> GetMarketPlacesAsync()
        {
            var list = new List<MarketPlace>();
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("SELECT Id, Name, Note FROM MarketPlace", connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new MarketPlace
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Note = reader.IsDBNull(2) ? null : reader.GetString(2)
                });
            }
            return list;
        }

        public async Task AddMarketPlaceAsync(MarketPlace marketPlace)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO MarketPlace (Name, Note) VALUES (@Name, @Note)", connection);
            command.Parameters.AddWithValue("@Name", marketPlace.Name);
            command.Parameters.AddWithValue("@Note", (object?)marketPlace.Note ?? DBNull.Value);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteMarketPlaceAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM MarketPlace WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }
    }
}