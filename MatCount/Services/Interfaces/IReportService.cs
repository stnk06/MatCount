using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;

namespace MatCount.Services.Interfaces
{
    public interface IReportService
    {
        Task<IEnumerable<FinancialStats>> GetFinancialStatsAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<MaterialStats>> GetTopMaterialsUsageAsync(DateTime startDate, DateTime endDate);

        // Новые сложные отчеты
        Task<IEnumerable<SupplierPurchaseReportItem>> GetSupplierReportAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<CategoryProductReportItem>> GetProductCatalogReportAsync();
        Task<IEnumerable<MaterialUsageReportItem>> GetDetailedUsageReportAsync(DateTime startDate, DateTime endDate);
    }
}