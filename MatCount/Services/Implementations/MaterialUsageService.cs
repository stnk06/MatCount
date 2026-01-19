using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class MaterialUsageService : IMaterialUsageService
    {
        private readonly DbConnectionFactory _connectionFactory;

        public MaterialUsageService(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = (SqlConnection)_connectionFactory.CreateConnection();
            await connection.OpenAsync();
            return connection;
        }

        public async Task<IEnumerable<MaterialUsing>> GetMaterialUsagesAsync()
        {
            var list = new List<MaterialUsing>();
            using var connection = await GetConnectionAsync();

            string sql = @"
                SELECT mu.Id, mu.Date, mu.Quantity, mu.MaterialId, m.Name AS MaterialName, u.Name AS UnitName
                FROM MaterialUsing mu
                JOIN Materials m ON mu.MaterialId = m.Id
                JOIN Unit u ON m.UnitId = u.Id
                ORDER BY mu.Date DESC";

            using var command = new SqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new MaterialUsing
                {
                    Id = reader.GetInt32(0),
                    Date = reader.GetDateTime(1),
                    Quantity = reader.GetInt32(2),
                    MaterialId = reader.GetInt32(3),
                    MaterialName = reader.GetString(4),
                    UnitName = reader.GetString(5),

                    OperationType = "Расход",
                    Description = "Списание материалов в производство",
                    IsExpense = true
                });
            }
            return list;
        }

        public async Task AddMaterialUsageAsync(MaterialUsing usage)
        {
            using var connection = await GetConnectionAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                using var cmdInsert = new SqlCommand("INSERT INTO MaterialUsing (Date, Quantity, MaterialId) VALUES (@Date, @Quantity, @MaterialId)", connection, transaction);
                cmdInsert.Parameters.AddWithValue("@Date", usage.Date);
                cmdInsert.Parameters.AddWithValue("@Quantity", usage.Quantity);
                cmdInsert.Parameters.AddWithValue("@MaterialId", usage.MaterialId);
                await cmdInsert.ExecuteNonQueryAsync();

                using var cmdUpdate = new SqlCommand("UPDATE Materials SET Quantity = Quantity - @Quantity WHERE Id = @Id", connection, transaction);
                cmdUpdate.Parameters.AddWithValue("@Quantity", usage.Quantity);
                cmdUpdate.Parameters.AddWithValue("@Id", usage.MaterialId);
                await cmdUpdate.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteMaterialUsageAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                int quantityToReturn = 0;
                int materialId = 0;

                using (var cmdGet = new SqlCommand("SELECT Quantity, MaterialId FROM MaterialUsing WHERE Id = @Id", connection, transaction))
                {
                    cmdGet.Parameters.AddWithValue("@Id", id);
                    using var reader = await cmdGet.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        quantityToReturn = reader.GetInt32(0);
                        materialId = reader.GetInt32(1);
                    }
                    else
                    {
                        return;
                    }
                }

                using (var cmdUpdate = new SqlCommand("UPDATE Materials SET Quantity = Quantity + @Quantity WHERE Id = @Id", connection, transaction))
                {
                    cmdUpdate.Parameters.AddWithValue("@Quantity", quantityToReturn);
                    cmdUpdate.Parameters.AddWithValue("@Id", materialId);
                    await cmdUpdate.ExecuteNonQueryAsync();
                }

                using (var cmdDelete = new SqlCommand("DELETE FROM MaterialUsing WHERE Id = @Id", connection, transaction))
                {
                    cmdDelete.Parameters.AddWithValue("@Id", id);
                    await cmdDelete.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}