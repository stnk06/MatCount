using System;

namespace MatCount.Models
{
    public class SupplierPurchaseReportItem
    {
        public string SupplierName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Cost { get; set; }
    }

    public class CategoryProductReportItem
    {
        public string CategoryName { get; set; } = string.Empty;
        public string Article { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
    }

    public class MaterialUsageReportItem
    {
        public string MaterialName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int Quantity { get; set; }
        public string UnitName { get; set; } = string.Empty;
    }
}