using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseCore.Data;
using WarehouseCore.Models;

namespace WarehouseCore.Services
{
    public class ProductService
    {
        private readonly WarehouseStorage storage;

        public ProductService(WarehouseStorage storage)
        {
            this.storage = storage;
        }

        public IReadOnlyList<ProductDetails> GetByWarehouse(int warehouseId)
        {
            return storage.Products.Where(x => x.WarehouseId == warehouseId).OrderBy(x => x.Name).Select(ToDetails).ToList();
        }

        public Product GetById(int id)
        {
            return storage.Products.FirstOrDefault(x => x.Id == id);
        }

        public Product GetByArticle(string article)
        {
            var fixedArticle = NormalizeArticle(article);
            return storage.Products.FirstOrDefault(x => string.Equals(x.Article, fixedArticle, StringComparison.OrdinalIgnoreCase));
        }

        public Product Add(ProductDraft draft)
        {
            ValidateDraft(draft, 0);

            var product = new Product
            {
                Id = storage.NextProductId++,
                WarehouseId = draft.WarehouseId,
                Article = draft.Article.Trim(),
                Name = draft.Name.Trim(),
                CategoryId = draft.CategoryId,
                ManufacturerId = draft.ManufacturerId,
                SupplierId = draft.SupplierId,
                Price = draft.Price,
                Quantity = draft.Quantity,
                DiscountPercent = draft.DiscountPercent,
                PhotoPath = draft.PhotoPath == null ? string.Empty : draft.PhotoPath.Trim()
            };

            storage.Products.Add(product);
            return product;
        }

        public Product Update(int id, ProductDraft draft)
        {
            var product = GetRequired(id);
            ValidateDraft(draft, id);

            product.WarehouseId = draft.WarehouseId;
            product.Article = draft.Article.Trim();
            product.Name = draft.Name.Trim();
            product.CategoryId = draft.CategoryId;
            product.ManufacturerId = draft.ManufacturerId;
            product.SupplierId = draft.SupplierId;
            product.Price = draft.Price;
            product.Quantity = draft.Quantity;
            product.DiscountPercent = draft.DiscountPercent;
            product.PhotoPath = draft.PhotoPath == null ? string.Empty : draft.PhotoPath.Trim();

            return product;
        }

        public bool Delete(int id)
        {
            var product = GetById(id);
            if (product == null)
            {
                return false;
            }

            storage.Products.Remove(product);
            return true;
        }

        public Product Receive(int id, int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Количество должно быть больше нуля");
            }

            var product = GetRequired(id);
            product.Quantity += quantity;
            return product;
        }

        public Product WriteOff(int id, int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Количество должно быть больше нуля");
            }

            var product = GetRequired(id);
            if (product.Quantity < quantity)
            {
                throw new InvalidOperationException("Недостаточно товара на складе");
            }

            product.Quantity -= quantity;
            return product;
        }

        private Product GetRequired(int id)
        {
            var product = GetById(id);
            if (product == null)
            {
                throw new InvalidOperationException("Товар не найден");
            }

            return product;
        }

        private ProductDetails ToDetails(Product product)
        {
            var category = storage.Categories.FirstOrDefault(x => x.Id == product.CategoryId);
            var manufacturer = storage.Manufacturers.FirstOrDefault(x => x.Id == product.ManufacturerId);
            var supplier = storage.Suppliers.FirstOrDefault(x => x.Id == product.SupplierId);

            return new ProductDetails
            {
                Id = product.Id,
                WarehouseId = product.WarehouseId,
                Article = product.Article,
                Name = product.Name,
                Category = category == null ? string.Empty : category.Name,
                Manufacturer = manufacturer == null ? string.Empty : manufacturer.Name,
                Supplier = supplier == null ? string.Empty : supplier.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                DiscountPercent = product.DiscountPercent,
                DiscountPrice = product.DiscountPrice,
                PhotoPath = product.PhotoPath
            };
        }

        private void ValidateDraft(ProductDraft draft, int id)
        {
            if (draft == null)
            {
                throw new ArgumentNullException("draft");
            }

            var article = NormalizeArticle(draft.Article);

            if (string.IsNullOrWhiteSpace(draft.Name))
            {
                throw new ArgumentException("Введите наименование товара");
            }

            if (draft.Price <= 0m)
            {
                throw new ArgumentException("Цена должна быть больше нуля");
            }

            if (draft.Quantity < 0)
            {
                throw new ArgumentException("Остаток не может быть меньше нуля");
            }

            if (draft.DiscountPercent < 0m || draft.DiscountPercent > 100m)
            {
                throw new ArgumentException("Скидка должна быть от 0 до 100");
            }

            if (!storage.Warehouses.Any(x => x.Id == draft.WarehouseId))
            {
                throw new InvalidOperationException("Склад не найден");
            }

            if (!storage.Categories.Any(x => x.Id == draft.CategoryId))
            {
                throw new InvalidOperationException("Категория не найдена");
            }

            if (!storage.Manufacturers.Any(x => x.Id == draft.ManufacturerId))
            {
                throw new InvalidOperationException("Производитель не найден");
            }

            if (!storage.Suppliers.Any(x => x.Id == draft.SupplierId))
            {
                throw new InvalidOperationException("Поставщик не найден");
            }

            if (storage.Products.Any(x => x.Id != id && string.Equals(x.Article, article, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Товар с таким артикулом уже существует");
            }
        }

        private static string NormalizeArticle(string article)
        {
            if (string.IsNullOrWhiteSpace(article))
            {
                throw new ArgumentException("Введите артикул товара");
            }

            return article.Trim();
        }
    }
}
