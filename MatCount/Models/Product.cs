namespace MatCount.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Article { get; set; } = string.Empty;
        public int ColorId { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public string CategoryName { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
    }
}