namespace QLKho.Models
{
    public class Account
    {
        public string id { get; set; }
        public string accountId { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string role { get; set; }
        public bool isActive { get; set; }
    }
}
