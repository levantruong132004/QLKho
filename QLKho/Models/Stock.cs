namespace QLKho.Models
{
    public class Stock
    {
        public string id { get; set; }
        public string stockId { get; set; }
        public string productId { get; set; }
        public int quantity { get; set; }
        public string warehouse { get; set; }
        public DateTime lastUpdate { get; set; }
    }
}
