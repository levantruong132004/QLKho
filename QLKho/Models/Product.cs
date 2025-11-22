namespace QLKho.Models
{
    public class Price
    {
        public int importPrice { get; set; }
        public int sellPrice { get; set; }
    }

    public class Product
    {
        public string id { get; set; }
        public string productId { get; set; }
        public string name { get; set; }
        public string categoryId { get; set; }
        public string supplierId { get; set; }
        public string unit { get; set; }
        public Price price { get; set; }
    }
}