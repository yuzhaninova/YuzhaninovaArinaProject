using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseCore.Data;
using WarehouseCore.Models;

namespace WarehouseCore.Services
{
    public class StockMovementService
    {
        private readonly WarehouseStorage storage;
        private readonly ProductService productService;

        public StockMovementService(WarehouseStorage storage, ProductService productService)
        {
            this.storage = storage;
            this.productService = productService;
        }

        public IReadOnlyList<StockDocument> GetAll()
        {
            return storage.StockDocuments.OrderByDescending(x => x.CreatedAt).ToList();
        }

        public IReadOnlyList<StockDocument> GetByWarehouse(int warehouseId)
        {
            return storage.StockDocuments.Where(x => x.WarehouseId == warehouseId).OrderByDescending(x => x.CreatedAt).ToList();
        }

        public StockDocument CreateIncoming(int productId, int quantity)
        {
            var product = productService.Receive(productId, quantity);
            return CreateDocument(product, quantity, StockDocumentType.Incoming);
        }

        public StockDocument CreateOutgoing(int productId, int quantity)
        {
            var product = productService.WriteOff(productId, quantity);
            return CreateDocument(product, quantity, StockDocumentType.Outgoing);
        }

        private StockDocument CreateDocument(Product product, int quantity, StockDocumentType type)
        {
            var document = new StockDocument
            {
                Id = storage.NextStockDocumentId++,
                WarehouseId = product.WarehouseId,
                Type = type,
                CreatedAt = DateTime.Now
            };

            document.Items.Add(new StockDocumentItem
            {
                ProductId = product.Id,
                Article = product.Article,
                Name = product.Name,
                Quantity = quantity
            });

            storage.StockDocuments.Add(document);
            return document;
        }
    }
}
