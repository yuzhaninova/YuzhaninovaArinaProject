using System.Collections.Generic;
using WarehouseCore.Models;

namespace WarehouseCore.Data
{
    public class WarehouseStorage
    {
        public List<Organization> Organizations { get; private set; }

        public List<Warehouse> Warehouses { get; private set; }

        public List<Product> Products { get; private set; }

        public List<StockDocument> StockDocuments { get; private set; }

        public List<Category> Categories { get; private set; }

        public List<Manufacturer> Manufacturers { get; private set; }

        public List<Supplier> Suppliers { get; private set; }

        public int NextOrganizationId { get; set; }

        public int NextWarehouseId { get; set; }

        public int NextProductId { get; set; }

        public int NextStockDocumentId { get; set; }

        public WarehouseStorage()
        {
            Organizations = new List<Organization>();
            Warehouses = new List<Warehouse>();
            Products = new List<Product>();
            StockDocuments = new List<StockDocument>();
            Categories = new List<Category>();
            Manufacturers = new List<Manufacturer>();
            Suppliers = new List<Supplier>();
            NextOrganizationId = 1;
            NextWarehouseId = 1;
            NextProductId = 1;
            NextStockDocumentId = 1;
        }
    }
}
