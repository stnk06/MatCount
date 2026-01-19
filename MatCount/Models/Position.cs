namespace MatCount.Models
{
    public class Position
    {
        public int Id { get; set; }
        public int OrderCode { get; set; }
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;
    }
}