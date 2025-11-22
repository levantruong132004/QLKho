namespace QLKho.Models
{
    public class Order
    {
        public string id { get; set; }
        public string orderId { get; set; }
        public string userId { get; set; }
        public DateTime orderDate { get; set; }
        public int total { get; set; }
        public string paymentMethod { get; set; }
        public string status { get; set; } // "paid" or "unpaid"
    }
}
