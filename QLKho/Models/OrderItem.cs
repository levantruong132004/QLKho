namespace QLKho.Models
{
    public class OrderItem
    {
        public string id { get; set; }
        public string orderId { get; set; }
        public string productId { get; set; }
        public int quantity { get; set; }
        public int price { get; set; }
    }
}
