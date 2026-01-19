namespace MatCount.Models
{
    public class DeficitItem
    {
        public string MaterialName { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public int RequiredQuantity { get; set; }  // Сколько нужно под заказы
        public int StockQuantity { get; set; }     // Сколько есть на складе
        public int DeficitQuantity { get; set; }   // Сколько не хватает (Required - Stock)
        public decimal EstimatedCost { get; set; } // Примерная стоимость закупки
    }
}