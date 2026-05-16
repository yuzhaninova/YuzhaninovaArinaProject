namespace WarehouseCore.Models
{
    public class StockDocumentItem
    {
        public int ProductId { get; set; }

        public string Article { get; set; }

        public string Name { get; set; }

        public int Quantity { get; set; }

        public StockDocumentItem()
        {
            Article = string.Empty;
            Name = string.Empty;
        }
    }
}
