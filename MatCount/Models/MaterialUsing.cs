using System;

namespace MatCount.Models
{
    public class MaterialUsing
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int Quantity { get; set; }
        public int MaterialId { get; set; }

        public string MaterialName { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;       
        public string OperationType { get; set; } = "Расход";      
        public string Description { get; set; } = "Списание со склада";
        public bool IsExpense { get; set; } = true;               
    }
}