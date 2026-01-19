using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class MaterialService : IMaterialService
    {
        private readonly DbConnectionFactory _connectionFactory;

        public MaterialService(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = (SqlConnection)_connectionFactory.CreateConnection();
            await connection.OpenAsync();
            return connection;
        }

        public async Task<IEnumerable<Material>> GetMaterialsAsync()
        {
            var materials = new List<Material>();
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("SELECT Id, Name, Description, Quantity, UnitId FROM Materials", connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                materials.Add(new Material
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Quantity = reader.GetInt32(3),
                    UnitId = reader.GetInt32(4)
                });
            }
            return materials;
        }

        public async Task AddMaterialAsync(Material material)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Materials (Name, Description, Quantity, UnitId) VALUES (@Name, @Description, @Quantity, @UnitId)", connection);
            command.Parameters.AddWithValue("@Name", material.Name);
            command.Parameters.AddWithValue("@Description", (object?)material.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@Quantity", material.Quantity);
            command.Parameters.AddWithValue("@UnitId", material.UnitId);
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateMaterialAsync(Material material)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("UPDATE Materials SET Name = @Name, Description = @Description, Quantity = @Quantity, UnitId = @UnitId WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Name", material.Name);
            command.Parameters.AddWithValue("@Description", (object?)material.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@Quantity", material.Quantity);
            command.Parameters.AddWithValue("@UnitId", material.UnitId);
            command.Parameters.AddWithValue("@Id", material.Id);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteMaterialAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM Materials WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }
    }
}