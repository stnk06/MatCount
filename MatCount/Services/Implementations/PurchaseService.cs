using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class PurchaseService : IPurchaseService
    {
        private readonly DbConnectionFactory _connectionFactory;

        public PurchaseService(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = (SqlConnection)_connectionFactory.CreateConnection();
            await connection.OpenAsync();
            return connection;
        }

        public async Task<IEnumerable<PurchaseOffer>> GetPurchaseOffersAsync()
        {
            var list = new List<PurchaseOffer>();
            using var connection = await GetConnectionAsync();

            string sql = @"
                SELECT 
                    po.Id, po.MaterialId, po.Cost, po.UnitId, po.SupplierId, po.Note,
                    m.Name AS MaterialName,
                    s.Name AS SupplierName,
                    u.Name AS UnitName
                FROM PurchaseOffers po
                JOIN Materials m ON po.MaterialId = m.Id
                JOIN Supplier s ON po.SupplierId = s.Id
                JOIN Unit u ON po.UnitId = u.Id";

            using var command = new SqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new PurchaseOffer
                {
                    Id = reader.GetInt32(0),
                    MaterialId = reader.GetInt32(1),
                    Cost = reader.GetDecimal(2),
                    UnitId = reader.GetInt32(3),
                    SupplierId = reader.GetInt32(4),
                    Note = reader.IsDBNull(5) ? null : reader.GetString(5),
                    MaterialName = reader.GetString(6),
                    SupplierName = reader.GetString(7),
                    UnitName = reader.GetString(8)
                });
            }
            return list;
        }

        public async Task AddPurchaseOfferAsync(PurchaseOffer offer)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO PurchaseOffers (MaterialId, Cost, UnitId, SupplierId, Note) VALUES (@MaterialId, @Cost, @UnitId, @SupplierId, @Note)", connection);
            command.Parameters.AddWithValue("@MaterialId", offer.MaterialId);
            command.Parameters.AddWithValue("@Cost", offer.Cost);
            command.Parameters.AddWithValue("@UnitId", offer.UnitId);
            command.Parameters.AddWithValue("@SupplierId", offer.SupplierId);
            command.Parameters.AddWithValue("@Note", (object?)offer.Note ?? DBNull.Value);
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeletePurchaseOfferAsync(int id)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("DELETE FROM PurchaseOffers WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<Purchase>> GetPurchasesAsync()
        {
            var list = new List<Purchase>();
            using var connection = await GetConnectionAsync();

            string sql = @"
                SELECT 
                    p.Id, p.Quantity, p.MaterialId, p.SupplierId, p.Execution, p.Date, p.Cost,
                    m.Name AS MaterialName,
                    s.Name AS SupplierName
                FROM Purchase p
                JOIN Materials m ON p.MaterialId = m.Id
                JOIN Supplier s ON p.SupplierId = s.Id";

            using var command = new SqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Purchase
                {
                    Id = reader.GetInt32(0),
                    Quantity = reader.GetInt32(1),
                    MaterialId = reader.GetInt32(2),
                    SupplierId = reader.GetInt32(3),
                    Execution = reader.GetBoolean(4),
                    Date = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    Cost = reader.GetDecimal(6),
                    MaterialName = reader.GetString(7),
                    SupplierName = reader.GetString(8)
                });
            }
            return list;
        }

        public async Task AddPurchaseAsync(Purchase purchase)
        {
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand("INSERT INTO Purchase (Quantity, MaterialId, SupplierId, Execution, Date, Cost) VALUES (@Quantity, @MaterialId, @SupplierId, @Execution, @Date, @Cost)", connection);
            command.Parameters.AddWithValue("@Quantity", purchase.Quantity);
            command.Parameters.AddWithValue("@MaterialId", purchase.MaterialId);
            command.Parameters.AddWithValue("@SupplierId", purchase.SupplierId);
            command.Parameters.AddWithValue("@Execution", purchase.Execution);
            command.Parameters.AddWithValue("@Date", (object?)purchase.Date ?? DBNull.Value);
            command.Parameters.AddWithValue("@Cost", purchase.Cost);
            await command.ExecuteNonQueryAsync();
        }
    }
}