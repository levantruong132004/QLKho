namespace QLKho.Models
{
    public class PriceHistory
    {
        public string id { get; set; }
        public string productId { get; set; }
        public int oldImportPrice { get; set; }
        public int newImportPrice { get; set; }
        public int oldSellPrice { get; set; }
        public int newSellPrice { get; set; }
        public DateTime changedDate { get; set; }
        public string changedBy { get; set; }
    }
}
