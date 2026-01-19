using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;

namespace MatCount.Services.Interfaces
{
    public interface IPdfExportService
    {
        void GenerateSupplierReport(IEnumerable<SupplierPurchaseReportItem> data, string filePath, DateTime start, DateTime end);
        void GenerateProductCatalog(IEnumerable<CategoryProductReportItem> data, string filePath);
        void GenerateUsageReport(IEnumerable<MaterialUsageReportItem> data, string filePath, DateTime start, DateTime end);
    }
}