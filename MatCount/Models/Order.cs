using System;

namespace MatCount.Models
{
    public class Order
    {
        public int Code { get; set; }
        public DateTime Date { get; set; }
        public int MarketPlaceId { get; set; }
        public bool Execution { get; set; }   
        public bool IsCancelled { get; set; }

        public string MarketPlaceName { get; set; } = string.Empty;
    }
}