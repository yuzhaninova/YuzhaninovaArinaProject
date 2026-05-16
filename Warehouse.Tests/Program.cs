using System;
using System.IO;
using System.Linq;
using WarehouseCore.Data;
using WarehouseCore.Models;
using WarehouseCore.Services;

namespace Warehouse.Tests
{
    internal static class Program
    {
        private static int passed;

        private static int failed;

        private static int Main()
        {
            Run("DirectoryService возвращает справочники", DirectoryServiceReturnsItems);
            Run("OrganizationService GetAll и GetById", OrganizationServiceReadsItems);
            Run("OrganizationService Add", OrganizationServiceAddsItem);
            Run("OrganizationService Update", OrganizationServiceUpdatesItem);
            Run("OrganizationService Delete", OrganizationServiceDeletesItem);
            Run("OrganizationService проверяет пустое название", OrganizationServiceRejectsEmptyName);
            Run("WarehouseService GetByOrganization и GetById", WarehouseServiceReadsItems);
            Run("WarehouseService Add", WarehouseServiceAddsItem);
            Run("WarehouseService Update", WarehouseServiceUpdatesItem);
            Run("WarehouseService Delete", WarehouseServiceDeletesItem);
            Run("WarehouseService проверяет организацию", WarehouseServiceRejectsMissingOrganization);
            Run("ProductService GetByWarehouse, GetById и GetByArticle", ProductServiceReadsItems);
            Run("ProductService Add", ProductServiceAddsItem);
            Run("ProductService Update", ProductServiceUpdatesItem);
            Run("ProductService Delete", ProductServiceDeletesItem);
            Run("ProductService Receive", ProductServiceReceivesItem);
            Run("ProductService WriteOff", ProductServiceWritesOffItem);
            Run("ProductService проверяет остаток", ProductServiceRejectsInvalidWriteOff);
            Run("ProductCsvImportService импортирует товары", ProductCsvImportServiceImportsProducts);
            Run("StockMovementService GetAll и GetByWarehouse", StockMovementServiceReadsDocuments);
            Run("StockMovementService CreateIncoming", StockMovementServiceCreatesIncomingDocument);
            Run("StockMovementService CreateOutgoing", StockMovementServiceCreatesOutgoingDocument);
            Run("WarehouseApplicationService создает сервисы", WarehouseApplicationServiceCreatesServices);
            Run("WarehouseApplicationService возвращает данные по контексту", WarehouseApplicationServiceReturnsContextData);
            Run("WarehouseApplicationService HasData", WarehouseApplicationServiceChecksData);

            Console.WriteLine("Passed: " + passed);
            Console.WriteLine("Failed: " + failed);

            return failed == 0 ? 0 : 1;
        }

        private static void DirectoryServiceReturnsItems()
        {
            var service = new DirectoryService(SeedDataFactory.Create());

            AssertTrue(service.GetCategories().Count >= 3);
            AssertTrue(service.GetManufacturers().Count >= 3);
            AssertTrue(service.GetSuppliers().Count >= 3);
        }

        private static void OrganizationServiceReadsItems()
        {
            var service = new OrganizationService(SeedDataFactory.Create());
            var items = service.GetAll();

            AssertTrue(items.Count >= 2);
            AssertEqual(items.First().Id, service.GetById(items.First().Id).Id);
            AssertNull(service.GetById(-1));
        }

        private static void OrganizationServiceAddsItem()
        {
            var service = new OrganizationService(SeedDataFactory.Create());
            var organization = service.Add(" Новая компания ");

            AssertEqual("Новая компания", organization.Name);
            AssertTrue(service.GetAll().Any(x => x.Id == organization.Id));
        }

        private static void OrganizationServiceUpdatesItem()
        {
            var service = new OrganizationService(SeedDataFactory.Create());
            var organization = service.GetAll().First();

            service.Update(organization.Id, "Обновленная компания");

            AssertEqual("Обновленная компания", service.GetById(organization.Id).Name);
        }

        private static void OrganizationServiceDeletesItem()
        {
            var storage = SeedDataFactory.Create();
            var service = new OrganizationService(storage);

            AssertTrue(service.Delete(1));
            AssertNull(service.GetById(1));
            AssertFalse(storage.Warehouses.Any(x => x.OrganizationId == 1));
            AssertFalse(service.Delete(-1));
        }

        private static void OrganizationServiceRejectsEmptyName()
        {
            var service = new OrganizationService(SeedDataFactory.Create());

            AssertThrows<ArgumentException>(delegate { service.Add(" "); });
        }

        private static void WarehouseServiceReadsItems()
        {
            var service = new WarehouseService(SeedDataFactory.Create());
            var items = service.GetByOrganization(1);

            AssertTrue(items.Count >= 1);
            AssertEqual(items.First().Id, service.GetById(items.First().Id).Id);
            AssertNull(service.GetById(-1));
        }

        private static void WarehouseServiceAddsItem()
        {
            var service = new WarehouseService(SeedDataFactory.Create());
            var warehouse = service.Add(1, " Новый склад ");

            AssertEqual("Новый склад", warehouse.Name);
            AssertTrue(service.GetByOrganization(1).Any(x => x.Id == warehouse.Id));
        }

        private static void WarehouseServiceUpdatesItem()
        {
            var service = new WarehouseService(SeedDataFactory.Create());
            var warehouse = service.GetByOrganization(1).First();

            service.Update(warehouse.Id, "Резервный склад");

            AssertEqual("Резервный склад", service.GetById(warehouse.Id).Name);
        }

        private static void WarehouseServiceDeletesItem()
        {
            var storage = SeedDataFactory.Create();
            var service = new WarehouseService(storage);

            AssertTrue(service.Delete(1));
            AssertNull(service.GetById(1));
            AssertFalse(storage.Products.Any(x => x.WarehouseId == 1));
            AssertFalse(service.Delete(-1));
        }

        private static void WarehouseServiceRejectsMissingOrganization()
        {
            var service = new WarehouseService(SeedDataFactory.Create());

            AssertThrows<InvalidOperationException>(delegate { service.Add(999, "Склад"); });
        }

        private static void ProductServiceReadsItems()
        {
            var service = new ProductService(SeedDataFactory.Create());
            var products = service.GetByWarehouse(1);

            AssertTrue(products.Count >= 1);
            AssertEqual(products.First().Id, service.GetById(products.First().Id).Id);
            AssertEqual(products.First().Article, service.GetByArticle(products.First().Article).Article);
            AssertNull(service.GetById(-1));
        }

        private static void ProductServiceAddsItem()
        {
            var service = new ProductService(SeedDataFactory.Create());
            var product = service.Add(CreateDraft("NEW-1"));

            AssertEqual("NEW-1", product.Article);
            AssertTrue(service.GetByWarehouse(1).Any(x => x.Id == product.Id));
        }

        private static void ProductServiceUpdatesItem()
        {
            var service = new ProductService(SeedDataFactory.Create());
            var product = service.GetByWarehouse(1).First();
            var draft = CreateDraft("UPD-1");
            draft.Name = "Обновленный товар";

            service.Update(product.Id, draft);

            AssertEqual("UPD-1", service.GetById(product.Id).Article);
            AssertEqual("Обновленный товар", service.GetById(product.Id).Name);
        }

        private static void ProductServiceDeletesItem()
        {
            var service = new ProductService(SeedDataFactory.Create());
            var product = service.GetByWarehouse(1).First();

            AssertTrue(service.Delete(product.Id));
            AssertNull(service.GetById(product.Id));
            AssertFalse(service.Delete(-1));
        }

        private static void ProductServiceReceivesItem()
        {
            var service = new ProductService(SeedDataFactory.Create());
            var product = service.GetById(1);
            var before = product.Quantity;

            service.Receive(product.Id, 3);

            AssertEqual(before + 3, service.GetById(product.Id).Quantity);
        }

        private static void ProductServiceWritesOffItem()
        {
            var service = new ProductService(SeedDataFactory.Create());
            var product = service.GetById(1);
            var before = product.Quantity;

            service.WriteOff(product.Id, 2);

            AssertEqual(before - 2, service.GetById(product.Id).Quantity);
        }

        private static void ProductServiceRejectsInvalidWriteOff()
        {
            var service = new ProductService(SeedDataFactory.Create());

            AssertThrows<InvalidOperationException>(delegate { service.WriteOff(1, 100000); });
            AssertThrows<ArgumentException>(delegate { service.Receive(1, 0); });
            AssertThrows<ArgumentException>(delegate { service.GetByArticle(" "); });
        }

        private static void ProductCsvImportServiceImportsProducts()
        {
            var storage = SeedDataFactory.Create();
            var productService = new ProductService(storage);
            var service = new ProductCsvImportService(storage, productService);
            var path = Path.Combine(Path.GetTempPath(), "warehouse_products_test.csv");

            File.WriteAllText(path, "Артикул;Наименование;Категория;Производитель;Поставщик;Цена;Остаток;Скидка;Фото" + Environment.NewLine + "CSV-1;Товар CSV;Новая категория;Новый производитель;Новый поставщик;125.50;7;5;");

            try
            {
                var count = service.Import(path, 1);
                var product = productService.GetByArticle("CSV-1");

                AssertEqual(1, count);
                AssertTrue(product != null);
                AssertEqual("Товар CSV", product.Name);
                AssertEqual(7, product.Quantity);
                AssertTrue(storage.Categories.Any(x => x.Name == "Новая категория"));
                AssertTrue(storage.Manufacturers.Any(x => x.Name == "Новый производитель"));
                AssertTrue(storage.Suppliers.Any(x => x.Name == "Новый поставщик"));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        private static void StockMovementServiceReadsDocuments()
        {
            var storage = SeedDataFactory.Create();
            var productService = new ProductService(storage);
            var service = new StockMovementService(storage, productService);

            service.CreateIncoming(1, 2);

            AssertEqual(1, service.GetAll().Count);
            AssertEqual(1, service.GetByWarehouse(1).Count);
            AssertEqual(0, service.GetByWarehouse(999).Count);
        }

        private static void StockMovementServiceCreatesIncomingDocument()
        {
            var storage = SeedDataFactory.Create();
            var productService = new ProductService(storage);
            var service = new StockMovementService(storage, productService);
            var product = productService.GetById(1);
            var before = product.Quantity;

            var document = service.CreateIncoming(product.Id, 4);

            AssertEqual(StockDocumentType.Incoming, document.Type);
            AssertEqual(before + 4, productService.GetById(product.Id).Quantity);
            AssertEqual(1, document.Items.Count);
            AssertEqual(4, document.Items[0].Quantity);
        }

        private static void StockMovementServiceCreatesOutgoingDocument()
        {
            var storage = SeedDataFactory.Create();
            var productService = new ProductService(storage);
            var service = new StockMovementService(storage, productService);
            var product = productService.GetById(1);
            var before = product.Quantity;

            var document = service.CreateOutgoing(product.Id, 2);

            AssertEqual(StockDocumentType.Outgoing, document.Type);
            AssertEqual(before - 2, productService.GetById(product.Id).Quantity);
            AssertEqual(1, document.Items.Count);
            AssertEqual(2, document.Items[0].Quantity);
        }

        private static void WarehouseApplicationServiceCreatesServices()
        {
            var service = new WarehouseApplicationService();

            AssertTrue(service.Directories != null);
            AssertTrue(service.Organizations != null);
            AssertTrue(service.Warehouses != null);
            AssertTrue(service.Products != null);
            AssertTrue(service.ProductImporter != null);
            AssertTrue(service.StockMovements != null);
        }

        private static void WarehouseApplicationServiceReturnsContextData()
        {
            var service = new WarehouseApplicationService();
            var organization = service.GetOrganizations().First();
            var warehouse = service.GetWarehouses(organization).First();

            AssertTrue(service.GetOrganizations().Count > 0);
            AssertTrue(service.GetWarehouses(organization).Count > 0);
            AssertTrue(service.GetProducts(warehouse).Count > 0);
            AssertEqual(0, service.GetStockDocuments(warehouse).Count);
            AssertEqual(0, service.GetWarehouses(null).Count);
            AssertEqual(0, service.GetProducts(null).Count);
        }

        private static void WarehouseApplicationServiceChecksData()
        {
            var service = new WarehouseApplicationService();

            AssertTrue(service.HasData());
        }

        private static ProductDraft CreateDraft(string article)
        {
            return new ProductDraft
            {
                WarehouseId = 1,
                Article = article,
                Name = "Тестовый товар",
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                Price = 100m,
                Quantity = 5,
                DiscountPercent = 0m,
                PhotoPath = string.Empty
            };
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                passed++;
                Console.WriteLine("[OK] " + name);
            }
            catch (Exception ex)
            {
                failed++;
                Console.WriteLine("[FAIL] " + name + ": " + ex.Message);
            }
        }

        private static void AssertTrue(bool condition)
        {
            if (!condition)
            {
                throw new Exception("Ожидалось истинное значение");
            }
        }

        private static void AssertFalse(bool condition)
        {
            if (condition)
            {
                throw new Exception("Ожидалось ложное значение");
            }
        }

        private static void AssertNull(object value)
        {
            if (value != null)
            {
                throw new Exception("Ожидалось пустое значение");
            }
        }

        private static void AssertEqual<T>(T expected, T actual)
        {
            if (!object.Equals(expected, actual))
            {
                throw new Exception("Ожидалось " + expected + ", получено " + actual);
            }
        }

        private static void AssertThrows<TException>(Action action) where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                return;
            }

            throw new Exception("Ожидалось исключение " + typeof(TException).Name);
        }
    }
}
