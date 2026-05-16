using System.Collections.Generic;
using System.Linq;
using WarehouseCore.Data;
using WarehouseCore.Models;

namespace WarehouseCore.Services
{
    public class DirectoryService
    {
        private readonly WarehouseStorage storage;

        public DirectoryService(WarehouseStorage storage)
        {
            this.storage = storage;
        }

        public IReadOnlyList<Category> GetCategories()
        {
            return storage.Categories.OrderBy(x => x.Name).ToList();
        }

        public IReadOnlyList<Manufacturer> GetManufacturers()
        {
            return storage.Manufacturers.OrderBy(x => x.Name).ToList();
        }

        public IReadOnlyList<Supplier> GetSuppliers()
        {
            return storage.Suppliers.OrderBy(x => x.Name).ToList();
        }
    }
}
