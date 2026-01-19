using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class SupplierService : ISupplierService
    {
        private readonly DbConnectionFactory _connectionFactory;

        public SupplierService(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = (SqlConnection)_connectionFactory.CreateConnection();
            await connection.OpenAsync();
            return connection;
        }

        public async Task<IEnumerable<Supplier>> GetSuppliersAsync()
        {
            var suppliers = new List<Supplier>();
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("SELECT Id, Name, Address, PhoneNumber, Fax, Note FROM Supplier", connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                suppliers.Add(new Supplier
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Address = reader.GetString(2),
                    PhoneNumber = reader.GetString(3),
                    Fax = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Note = reader.IsDBNull(5) ? null : reader.GetString(5)
                });
            }
            return suppliers;
        }

        public async Task AddSupplierAsync(Supplier supplier)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Supplier (Name, Address, PhoneNumber, Fax, Note) VALUES (@Name, @Address, @PhoneNumber, @Fax, @Note)", connection);
            command.Parameters.AddWithValue("@Name", supplier.Name);
            command.Parameters.AddWithValue("@Address", supplier.Address);
            command.Parameters.AddWithValue("@PhoneNumber", supplier.PhoneNumber);
            command.Parameters.AddWithValue("@Fax", (object?)supplier.Fax ?? DBNull.Value);
            command.Parameters.AddWithValue("@Note", (object?)supplier.Note ?? DBNull.Value);
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateSupplierAsync(Supplier supplier)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("UPDATE Supplier SET Name = @Name, Address = @Address, PhoneNumber = @PhoneNumber, Fax = @Fax, Note = @Note WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Name", supplier.Name);
            command.Parameters.AddWithValue("@Address", supplier.Address);
            command.Parameters.AddWithValue("@PhoneNumber", supplier.PhoneNumber);
            command.Parameters.AddWithValue("@Fax", (object?)supplier.Fax ?? DBNull.Value);
            command.Parameters.AddWithValue("@Note", (object?)supplier.Note ?? DBNull.Value);
            command.Parameters.AddWithValue("@Id", supplier.Id);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteSupplierAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM Supplier WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }
    }
}