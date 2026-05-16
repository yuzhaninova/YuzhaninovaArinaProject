using WarehouseCore.Models;

namespace WarehouseCore.Data
{
    public static class SeedDataFactory
    {
        public static WarehouseStorage Create()
        {
            var storage = new WarehouseStorage();

            storage.Categories.Add(new Category(1, "Компьютеры"));
            storage.Categories.Add(new Category(2, "Комплектующие"));
            storage.Categories.Add(new Category(3, "Периферия"));

            storage.Manufacturers.Add(new Manufacturer(1, "Acer"));
            storage.Manufacturers.Add(new Manufacturer(2, "Logitech"));
            storage.Manufacturers.Add(new Manufacturer(3, "Kingston"));

            storage.Suppliers.Add(new Supplier(1, "ТехноСнаб"));
            storage.Suppliers.Add(new Supplier(2, "Север Поставка"));
            storage.Suppliers.Add(new Supplier(3, "СкладМаркет"));

            storage.Organizations.Add(new Organization(1, "Рога и копыта, ООО"));
            storage.Organizations.Add(new Organization(2, "Пупкин и сыновья, ООО"));

            storage.Warehouses.Add(new Warehouse(1, 1, "Склад Рогов и Копыт №1"));
            storage.Warehouses.Add(new Warehouse(2, 1, "Склад Рогов и Копыт №2"));
            storage.Warehouses.Add(new Warehouse(3, 2, "Главный склад Пупкин и сыновья"));

            storage.Products.Add(new Product { Id = 1, WarehouseId = 1, Article = "NB-001", Name = "Ноутбук Acer Aspire", CategoryId = 1, ManufacturerId = 1, SupplierId = 1, Price = 68900m, Quantity = 7, DiscountPercent = 5m, PhotoPath = string.Empty });
            storage.Products.Add(new Product { Id = 2, WarehouseId = 1, Article = "MS-120", Name = "Мышь Logitech M185", CategoryId = 3, ManufacturerId = 2, SupplierId = 2, Price = 1450m, Quantity = 34, DiscountPercent = 0m, PhotoPath = string.Empty });
            storage.Products.Add(new Product { Id = 3, WarehouseId = 2, Article = "RAM-16", Name = "Оперативная память Kingston 16GB", CategoryId = 2, ManufacturerId = 3, SupplierId = 3, Price = 4290m, Quantity = 18, DiscountPercent = 10m, PhotoPath = string.Empty });
            storage.Products.Add(new Product { Id = 4, WarehouseId = 3, Article = "KB-220", Name = "Клавиатура Logitech K120", CategoryId = 3, ManufacturerId = 2, SupplierId = 1, Price = 1190m, Quantity = 22, DiscountPercent = 0m, PhotoPath = string.Empty });

            storage.NextOrganizationId = 3;
            storage.NextWarehouseId = 4;
            storage.NextProductId = 5;

            return storage;
        }
    }
}
