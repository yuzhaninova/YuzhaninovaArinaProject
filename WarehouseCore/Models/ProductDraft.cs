namespace WarehouseCore.Models
{
    public class ProductDraft
    {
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

        public ProductDraft()
        {
            Article = string.Empty;
            Name = string.Empty;
            PhotoPath = string.Empty;
        }
    }
}
