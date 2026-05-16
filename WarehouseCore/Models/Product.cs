using System;

namespace WarehouseCore.Models
{
    public class Product
    {
        public int Id { get; set; }

        public int WarehouseId { get; set; }

        public string Article { get; set; }

        public string Name { get; set; }

        public int CategoryId { get; set; }

        public int ManufacturerId { get; set; }

        public int SupplierId { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal DiscountPercent { get; set; }

        public string PhotoPath { get; set; }

        public decimal DiscountPrice
        {
            get { return Math.Round(Price * (100m - DiscountPercent) / 100m, 2); }
        }

        public Product()
        {
            Article = string.Empty;
            Name = string.Empty;
            PhotoPath = string.Empty;
        }
    }
}
