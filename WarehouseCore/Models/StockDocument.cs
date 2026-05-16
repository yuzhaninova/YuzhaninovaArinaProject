using System;
using System.Collections.Generic;

namespace WarehouseCore.Models
{
    public class StockDocument
    {
        public int Id { get; set; }

        public int WarehouseId { get; set; }

        public StockDocumentType Type { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<StockDocumentItem> Items { get; private set; }

        public StockDocument()
        {
            CreatedAt = DateTime.Now;
            Items = new List<StockDocumentItem>();
        }
    }
}
