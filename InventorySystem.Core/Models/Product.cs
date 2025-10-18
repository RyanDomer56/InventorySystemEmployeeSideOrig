using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace InventorySystem.Core.Models
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("barcode")]
        public string Barcode { get; set; }

        [BsonElement("sku")]
        public string SKU { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("description")]
        public string Description { get; set; }

        [BsonElement("quantity")]
        public int Quantity { get; set; }

        [BsonElement("price")]
        public decimal Price { get; set; }

        [BsonElement("location")]
        public string Location { get; set; }

        [BsonElement("supplier")]
        public Supplier Supplier { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Helper properties for UI
        public string Status
        {
            get
            {
                if (Quantity == 0) return "out-of-stock";
                if (Quantity <= 5) return "low-stock";
                return "in-stock";
            }
        }

        public string StatusText
        {
            get
            {
                if (Quantity == 0) return "Out of Stock";
                if (Quantity <= 5) return "Low Stock";
                return "In Stock";
            }
        }
    }

    public class Supplier
    {
        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("contactPerson")]
        public string ContactPerson { get; set; }

        [BsonElement("phone")]
        public string Phone { get; set; }

        [BsonElement("email")]
        public string Email { get; set; }
    }
}