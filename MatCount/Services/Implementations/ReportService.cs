using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class ReportService : IReportService
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ReportService(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = (SqlConnection)_connectionFactory.CreateConnection();
            await connection.OpenAsync();
            return connection;
        }

        public async Task<IEnumerable<FinancialStats>> GetFinancialStatsAsync(DateTime startDate, DateTime endDate)
        {
            var list = new List<FinancialStats>();
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand(@"
                SELECT [Date], SUM(Cost) 
                FROM Purchase 
                WHERE [Date] >= @StartDate AND [Date] <= @EndDate AND Execution = 1 
                GROUP BY [Date] 
                ORDER BY [Date]", connection);

            command.Parameters.AddWithValue("@StartDate", startDate);
            command.Parameters.AddWithValue("@EndDate", endDate);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new FinancialStats
                {
                    Date = reader.GetDateTime(0),
                    TotalCost = reader.GetDecimal(1)
                });
            }
            return list;
        }

        public async Task<IEnumerable<MaterialStats>> GetTopMaterialsUsageAsync(DateTime startDate, DateTime endDate)
        {
            var list = new List<MaterialStats>();
            using var connection = await GetConnectionAsync();
            using var command = new SqlCommand(@"
                SELECT TOP 5 m.Name, SUM(mu.Quantity) as Total
                FROM MaterialUsing mu
                JOIN Materials m ON mu.MaterialId = m.Id
                WHERE mu.[Date] >= @StartDate AND mu.[Date] <= @EndDate
                GROUP BY m.Name
                ORDER BY Total DESC", connection);

            command.Parameters.AddWithValue("@StartDate", startDate);
            command.Parameters.AddWithValue("@EndDate", endDate);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new MaterialStats
                {
                    MaterialName = reader.GetString(0),
                    TotalQuantity = reader.GetInt32(1)
                });
            }
            return list;
        }

        // 1. Отчет по закупкам (Группировка по Поставщику)
        public async Task<IEnumerable<SupplierPurchaseReportItem>> GetSupplierReportAsync(DateTime startDate, DateTime endDate)
        {
            var list = new List<SupplierPurchaseReportItem>();
            using var connection = await GetConnectionAsync();

            string sql = @"
                SELECT s.Name, p.Date, m.Name, p.Quantity, p.Cost
                FROM Purchase p
                JOIN Supplier s ON p.SupplierId = s.Id
                JOIN Materials m ON p.MaterialId = m.Id
                WHERE p.Date >= @StartDate AND p.Date <= @EndDate
                ORDER BY s.Name, p.Date";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@StartDate", startDate);
            command.Parameters.AddWithValue("@EndDate", endDate);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new SupplierPurchaseReportItem
                {
                    SupplierName = reader.GetString(0),
                    Date = reader.GetDateTime(1),
                    MaterialName = reader.GetString(2),
                    Quantity = reader.GetInt32(3),
                    Cost = reader.GetDecimal(4)
                });
            }
            return list;
        }

        // 2. Каталог продукции (Группировка по Категории)
        public async Task<IEnumerable<CategoryProductReportItem>> GetProductCatalogReportAsync()
        {
            var list = new List<CategoryProductReportItem>();
            using var connection = await GetConnectionAsync();

            string sql = @"
                SELECT c.Name, p.Article, p.Name, col.Name
                FROM Product p
                JOIN Category c ON p.CategoryId = c.Id
                JOIN Color col ON p.ColorId = col.Id
                ORDER BY c.Name, p.Name";

            using var command = new SqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new CategoryProductReportItem
                {
                    CategoryName = reader.GetString(0),
                    Article = reader.GetString(1),
                    ProductName = reader.GetString(2),
                    ColorName = reader.GetString(3)
                });
            }
            return list;
        }

        // 3. Детальный расход (Группировка по Материалу)
        public async Task<IEnumerable<MaterialUsageReportItem>> GetDetailedUsageReportAsync(DateTime startDate, DateTime endDate)
        {
            var list = new List<MaterialUsageReportItem>();
            using var connection = await GetConnectionAsync();

            string sql = @"
                SELECT m.Name, mu.Date, mu.Quantity, u.Name
                FROM MaterialUsing mu
                JOIN Materials m ON mu.MaterialId = m.Id
                JOIN Unit u ON m.UnitId = u.Id
                WHERE mu.Date >= @StartDate AND mu.Date <= @EndDate
                ORDER BY m.Name, mu.Date";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@StartDate", startDate);
            command.Parameters.AddWithValue("@EndDate", endDate);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new MaterialUsageReportItem
                {
                    MaterialName = reader.GetString(0),
                    Date = reader.GetDateTime(1),
                    Quantity = reader.GetInt32(2),
                    UnitName = reader.GetString(3)
                });
            }
            return list;
        }
    }
}