using System;

namespace MatCount.Models
{
    // Класс для графика затрат (Линейный график)
    public class FinancialStats
    {
        public DateTime Date { get; set; }
        public decimal TotalCost { get; set; }
    }

    // Класс для диаграммы расхода материалов (Круговая или столбчатая)
    public class MaterialStats
    {
        public string MaterialName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
    }
}