namespace WarehouseCore.Models
{
    public class ProductDetails
    {
        public int Id { get; set; }

        public int WarehouseId { get; set; }

        public string Article { get; set; }

        public string Name { get; set; }

        public string Category { get; set; }

        public string Manufacturer { get; set; }

        public string Supplier { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal DiscountPercent { get; set; }

        public decimal DiscountPrice { get; set; }

        public string PhotoPath { get; set; }

        public ProductDetails()
        {
            Article = string.Empty;
            Name = string.Empty;
            Category = string.Empty;
            Manufacturer = string.Empty;
            Supplier = string.Empty;
            PhotoPath = string.Empty;
        }
    }
}
