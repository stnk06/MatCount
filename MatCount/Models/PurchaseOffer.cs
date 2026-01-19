namespace MatCount.Models
{
    public class PurchaseOffer
    {
        public int Id { get; set; }
        public int MaterialId { get; set; }
        public decimal Cost { get; set; }
        public int UnitId { get; set; }
        public int SupplierId { get; set; }
        public string? Note { get; set; }

        public string MaterialName { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
    }
}