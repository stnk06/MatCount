using System;

namespace MatCount.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int MaterialId { get; set; }
        public int SupplierId { get; set; }
        public bool Execution { get; set; }
        public DateTime? Date { get; set; }
        public decimal Cost { get; set; }

        public string MaterialName { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
    }
}