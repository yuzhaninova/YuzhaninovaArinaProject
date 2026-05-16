using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using WarehouseCore.Data;
using WarehouseCore.Models;

namespace WarehouseCore.Services
{
    public class ProductCsvImportService
    {
        private readonly WarehouseStorage storage;
        private readonly ProductService productService;

        public ProductCsvImportService(WarehouseStorage storage, ProductService productService)
        {
            this.storage = storage;
            this.productService = productService;
        }

        public int Import(string path, int warehouseId)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(ServiceMessages.ImportFileRequired);
            }

            if (!File.Exists(path))
            {
                throw new FileNotFoundException(ServiceMessages.ImportFileNotFound, path);
            }

            var imported = 0;
            foreach (var line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line) || IsHeader(line))
                {
                    continue;
                }

                productService.Add(ParseLine(line, warehouseId));
                imported++;
            }

            return imported;
        }

        private ProductDraft ParseLine(string line, int warehouseId)
        {
            var parts = line.Split(';');
            if (parts.Length < 8)
            {
                throw new FormatException(ServiceMessages.ImportLineInvalid);
            }

            return new ProductDraft
            {
                WarehouseId = warehouseId,
                Article = parts[0].Trim(),
                Name = parts[1].Trim(),
                CategoryId = GetOrCreateCategory(parts[2]),
                ManufacturerId = GetOrCreateManufacturer(parts[3]),
                SupplierId = GetOrCreateSupplier(parts[4]),
                Price = ParseDecimal(parts[5]),
                Quantity = ParseInt(parts[6]),
                DiscountPercent = ParseDecimal(parts[7]),
                PhotoPath = parts.Length > 8 ? parts[8].Trim() : string.Empty
            };
        }

        private int GetOrCreateCategory(string name)
        {
            return GetOrCreate(storage.Categories, name, delegate(int id, string fixedName) { return new Category(id, fixedName); });
        }

        private int GetOrCreateManufacturer(string name)
        {
            return GetOrCreate(storage.Manufacturers, name, delegate(int id, string fixedName) { return new Manufacturer(id, fixedName); });
        }

        private int GetOrCreateSupplier(string name)
        {
            return GetOrCreate(storage.Suppliers, name, delegate(int id, string fixedName) { return new Supplier(id, fixedName); });
        }

        private static int GetOrCreate<T>(List<T> items, string name, Func<int, string, T> create) where T : DirectoryItem
        {
            var fixedName = NormalizeName(name);
            var existing = items.FirstOrDefault(x => string.Equals(x.Name, fixedName, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                return existing.Id;
            }

            var id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
            var item = create(id, fixedName);
            items.Add(item);
            return id;
        }

        private static string NormalizeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new FormatException(ServiceMessages.ImportDirectoryNameRequired);
            }

            return name.Trim();
        }

        private static decimal ParseDecimal(string value)
        {
            decimal result;
            var fixedValue = value.Trim();
            var style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
            if (decimal.TryParse(fixedValue, style, CultureInfo.CurrentCulture, out result))
            {
                return result;
            }

            if (decimal.TryParse(fixedValue.Replace(',', '.'), style, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            throw new FormatException(ServiceMessages.ImportNumberInvalid);
        }

        private static int ParseInt(string value)
        {
            int result;
            if (!int.TryParse(value.Trim(), out result))
            {
                throw new FormatException(ServiceMessages.ImportNumberInvalid);
            }

            return result;
        }

        private static bool IsHeader(string line)
        {
            var value = line.ToLowerInvariant();
            return value.Contains("артикул");
        }
    }
}
