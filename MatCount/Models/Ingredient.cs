namespace MatCount.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int MaterialId { get; set; }
        public int Quantity { get; set; }

        public string MaterialName { get; set; } = string.Empty;
    }
}