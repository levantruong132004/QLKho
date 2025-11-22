namespace QLKho.Models
{
    public class StockHistory
    {
        public string id { get; set; }
        public string productId { get; set; }
        public string transactionType { get; set; } // "import", "export", "order"
        public int quantityChange { get; set; }
        public int quantityBefore { get; set; }
        public int quantityAfter { get; set; }
        public string referenceId { get; set; } // orderId or importId
        public DateTime transactionDate { get; set; }
    }
}
