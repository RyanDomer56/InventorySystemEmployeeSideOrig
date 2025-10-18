using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InventorySystem.Core.Models
{
    public class ProductVariant
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("productId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; }

        [BsonElement("variantName")]
        public string VariantName { get; set; }

        [BsonElement("size")]
        public string Size { get; set; }

        [BsonElement("color")]
        public string Color { get; set; }

        [BsonElement("sku")]
        public string SKU { get; set; }

        [BsonElement("price")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }

        [BsonElement("stockQuantity")]
        public int StockQuantity { get; set; }

        [BsonElement("minimumStock")]
        public int MinimumStock { get; set; }

        [BsonElement("weight")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Weight { get; set; }

        [BsonElement("dimensions")]
        public string Dimensions { get; set; }

        // Image
        [BsonElement("variantImg")]
        public string VariantImg { get; set; } // URL or path to product image

        // NEW: Core Employee Features
        [BsonElement("location")]
        public string Location { get; set; } = "Warehouse A1"; // Default location

        [BsonElement("expirationDate")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? ExpirationDate { get; set; } // Null for non-perishable items

        [BsonElement("batchNumber")]
        public string BatchNumber { get; set; } // For tracking batches

        [BsonElement("supplierName")]
        public string SupplierName { get; set; } = "Default Supplier";

        [BsonElement("lastStockIn")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? LastStockIn { get; set; } // When was it last restocked

        [BsonElement("lastStockOut")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? LastStockOut { get; set; } // When was it last sold/used

        [BsonElement("stockMovements")]
        public List<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

        // Existing fields
        [BsonElement("createdAt")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("isActive")]
        public bool IsActive { get; set; } = true;

        // Calculated Properties
        [BsonIgnore]
        public bool IsExpired => ExpirationDate.HasValue && ExpirationDate.Value <= DateTime.UtcNow;

        [BsonIgnore]
        public bool IsExpiringSoon => ExpirationDate.HasValue && ExpirationDate.Value <= DateTime.UtcNow.AddDays(30);

        [BsonIgnore]
        public bool IsLowStock => StockQuantity <= MinimumStock;

        [BsonIgnore]
        public bool IsOutOfStock => StockQuantity == 0;
    }

    // New class for tracking stock movements
    public class StockMovement
    {
        [BsonElement("movementType")]
        public string MovementType { get; set; } // "StockIn", "StockOut", "Transfer", "Adjustment", "Count"

        [BsonElement("quantity")]
        public int Quantity { get; set; }

        [BsonElement("fromLocation")]
        public string FromLocation { get; set; }

        [BsonElement("toLocation")]
        public string ToLocation { get; set; }

        [BsonElement("employeeId")]
        public string EmployeeId { get; set; }

        [BsonElement("employeeName")]
        public string EmployeeName { get; set; }

        [BsonElement("reason")]
        public string Reason { get; set; } // "Sale", "Receiving", "Transfer", "Damage", "Loss", etc.

        [BsonElement("notes")]
        public string Notes { get; set; }

        [BsonElement("timestamp")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [BsonElement("batchNumber")]
        public string BatchNumber { get; set; }

        [BsonElement("expirationDate")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? ExpirationDate { get; set; }
    }
}