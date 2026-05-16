using System.Collections.Generic;
using WarehouseCore.Data;
using WarehouseCore.Models;

namespace WarehouseCore.Services
{
    public class WarehouseApplicationService
    {
        private readonly WarehouseStorage storage;

        public DirectoryService Directories { get; private set; }

        public OrganizationService Organizations { get; private set; }

        public WarehouseService Warehouses { get; private set; }

        public ProductService Products { get; private set; }

        public ProductCsvImportService ProductImporter { get; private set; }

        public StockMovementService StockMovements { get; private set; }

        public WarehouseApplicationService()
            : this(SeedDataFactory.Create())
        {
        }

        public WarehouseApplicationService(WarehouseStorage storage)
        {
            this.storage = storage;
            Directories = new DirectoryService(storage);
            Organizations = new OrganizationService(storage);
            Warehouses = new WarehouseService(storage);
            Products = new ProductService(storage);
            ProductImporter = new ProductCsvImportService(storage, Products);
            StockMovements = new StockMovementService(storage, Products);
        }

        public IReadOnlyList<Organization> GetOrganizations()
        {
            return Organizations.GetAll();
        }

        public IReadOnlyList<Warehouse> GetWarehouses(Organization organization)
        {
            return organization == null ? new List<Warehouse>() : Warehouses.GetByOrganization(organization.Id);
        }

        public IReadOnlyList<ProductDetails> GetProducts(Warehouse warehouse)
        {
            return warehouse == null ? new List<ProductDetails>() : Products.GetByWarehouse(warehouse.Id);
        }

        public IReadOnlyList<StockDocument> GetStockDocuments(Warehouse warehouse)
        {
            return warehouse == null ? new List<StockDocument>() : StockMovements.GetByWarehouse(warehouse.Id);
        }

        public bool HasData()
        {
            return storage.Organizations.Count > 0 || storage.Warehouses.Count > 0 || storage.Products.Count > 0;
        }
    }
}
