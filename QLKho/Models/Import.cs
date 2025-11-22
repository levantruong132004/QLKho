using System;
using System.Collections.Generic;

namespace QLKho.Models
{
    public class ImportItem
    {
        public string productId { get; set; }
        public string productName { get; set; }
        public int quantity { get; set; }
        public int importPrice { get; set; }
    }

    public class Import
    {
        public string id { get; set; }
        public string importId { get; set; }
        public string supplierId { get; set; }
        public DateTime importDate { get; set; }
        public int totalAmount { get; set; }
        public string status { get; set; }
        public string note { get; set; }
        public List<ImportItem> items { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}
