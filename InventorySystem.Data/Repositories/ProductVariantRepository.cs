using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using InventorySystem.Core.Models;
using InventorySystem.Core.Interfaces;
using MongoDB.Bson;
using System.Linq;

namespace InventorySystem.Data.Repositories
{
    public class ProductVariantRepository : IProductVariantRepository
    {
        private readonly IMongoCollection<ProductVariant> _productVariants;

        public ProductVariantRepository()
        {
            try
            {
                var context = new MongoDbContext();
                var collectionName = ConfigurationManager.AppSettings["ProductVariantsCollection"] ?? "ProductVariants";
                _productVariants = context.GetCollection<ProductVariant>(collectionName);
                
                // Create indexes for fast lookups including enhanced fields
                CreateIndexes();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MongoDB connection error: {ex.Message}");
                throw;
            }
        }

        private void CreateIndexes()
        {
            try
            {
                // Create unique index on SKU
                var skuIndexKeys = Builders<ProductVariant>.IndexKeys.Ascending(p => p.SKU);
                var skuIndexOptions = new CreateIndexOptions { Unique = true, Name = "sku_unique_index" };
                _productVariants.Indexes.CreateOne(new CreateIndexModel<ProductVariant>(skuIndexKeys, skuIndexOptions));

                // Create index on ProductId
                var productIdIndexKeys = Builders<ProductVariant>.IndexKeys.Ascending(p => p.ProductId);
                var productIdOptions = new CreateIndexOptions { Name = "product_id_index" };
                _productVariants.Indexes.CreateOne(new CreateIndexModel<ProductVariant>(productIdIndexKeys, productIdOptions));

                // Create index on IsActive
                var activeIndexKeys = Builders<ProductVariant>.IndexKeys.Ascending(p => p.IsActive);
                var activeOptions = new CreateIndexOptions { Name = "is_active_index" };
                _productVariants.Indexes.CreateOne(new CreateIndexModel<ProductVariant>(activeIndexKeys, activeOptions));

                // ENHANCED FIELDS INDEXES
                
                // Create location index
                var locationIndexKeys = Builders<ProductVariant>.IndexKeys.Ascending(p => p.Location);
                var locationOptions = new CreateIndexOptions { Name = "location_index" };
                _productVariants.Indexes.CreateOne(new CreateIndexModel<ProductVariant>(locationIndexKeys, locationOptions));

                // Create expiration date index
                var expirationIndexKeys = Builders<ProductVariant>.IndexKeys.Ascending(p => p.ExpirationDate);
                var expirationOptions = new CreateIndexOptions { Name = "expiration_date_index" };
                _productVariants.Indexes.CreateOne(new CreateIndexModel<ProductVariant>(expirationIndexKeys, expirationOptions));

                // Create supplier index
                var supplierIndexKeys = Builders<ProductVariant>.IndexKeys.Ascending(p => p.SupplierName);
                var supplierOptions = new CreateIndexOptions { Name = "supplier_index" };
                _productVariants.Indexes.CreateOne(new CreateIndexModel<ProductVariant>(supplierIndexKeys, supplierOptions));

                // Create batch number index
                var batchIndexKeys = Builders<ProductVariant>.IndexKeys.Ascending(p => p.BatchNumber);
                var batchOptions = new CreateIndexOptions { Name = "batch_number_index" };
                _productVariants.Indexes.CreateOne(new CreateIndexModel<ProductVariant>(batchIndexKeys, batchOptions));

                // Create compound index for common queries (location + stock + active)
                var compoundIndexKeys = Builders<ProductVariant>.IndexKeys
                    .Ascending(p => p.Location)
                    .Ascending(p => p.StockQuantity)
                    .Ascending(p => p.IsActive);
                var compoundOptions = new CreateIndexOptions { Name = "location_stock_active_index" };
                _productVariants.Indexes.CreateOne(new CreateIndexModel<ProductVariant>(compoundIndexKeys, compoundOptions));

                // Create text search index for enhanced search
                var textIndexKeys = Builders<ProductVariant>.IndexKeys
                    .Text(p => p.VariantName)
                    .Text(p => p.SKU)
                    .Text(p => p.Location)
                    .Text(p => p.SupplierName)
                    .Text(p => p.BatchNumber);
                var textOptions = new CreateIndexOptions { Name = "enhanced_search_text_index" };
                _productVariants.Indexes.CreateOne(new CreateIndexModel<ProductVariant>(textIndexKeys, textOptions));

                System.Diagnostics.Debug.WriteLine("? All indexes created successfully including enhanced fields");
            }
            catch (Exception ex)
            {
                // Indexes might already exist
                System.Diagnostics.Debug.WriteLine($"Index creation error (this is normal if indexes already exist): {ex.Message}");
            }
        }

        public async Task<ProductVariant> GetByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !IsValidObjectId(id))
                return null;

            var filter = Builders<ProductVariant>.Filter.Eq(p => p.Id, id);
            return await _productVariants.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<ProductVariant> GetBySKUAsync(string sku)
        {
            if (string.IsNullOrEmpty(sku))
                return null;

            var filter = Builders<ProductVariant>.Filter.Eq(p => p.SKU, sku);
            return await _productVariants.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<List<ProductVariant>> GetAllAsync()
        {
            return await _productVariants.Find(new BsonDocument()).ToListAsync();
        }

        public async Task<List<ProductVariant>> GetActiveAsync()
        {
            var filter = Builders<ProductVariant>.Filter.Eq(p => p.IsActive, true);
            return await _productVariants.Find(filter).ToListAsync();
        }

        public async Task<List<ProductVariant>> GetByProductIdAsync(string productId)
        {
            if (string.IsNullOrEmpty(productId))
                return new List<ProductVariant>();

            var filter = Builders<ProductVariant>.Filter.And(
                Builders<ProductVariant>.Filter.Eq(p => p.ProductId, productId),
                Builders<ProductVariant>.Filter.Eq(p => p.IsActive, true)
            );
            return await _productVariants.Find(filter).ToListAsync();
        }

        public async Task<List<ProductVariant>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return await GetActiveAsync();

            // Use text search index for better performance
            var filter = Builders<ProductVariant>.Filter.And(
                Builders<ProductVariant>.Filter.Eq(p => p.IsActive, true),
                Builders<ProductVariant>.Filter.Text(searchTerm)
            );
            
            return await _productVariants.Find(filter).ToListAsync();
        }

        public async Task<ProductVariant> CreateAsync(ProductVariant productVariant)
        {
            productVariant.CreatedAt = DateTime.UtcNow;
            productVariant.UpdatedAt = DateTime.UtcNow;
            productVariant.IsActive = true;
            
            // Set defaults for enhanced fields if not provided
            if (string.IsNullOrEmpty(productVariant.Location))
                productVariant.Location = "Warehouse A1";
            
            if (string.IsNullOrEmpty(productVariant.SupplierName))
                productVariant.SupplierName = "Default Supplier";
            
            if (productVariant.StockMovements == null)
                productVariant.StockMovements = new List<StockMovement>();
            
            await _productVariants.InsertOneAsync(productVariant);
            return productVariant;
        }

        public async Task<bool> UpdateAsync(string id, ProductVariant productVariant)
        {
            if (string.IsNullOrEmpty(id) || !IsValidObjectId(id))
                return false;

            productVariant.Id = id;
            productVariant.UpdatedAt = DateTime.UtcNow;
            
            var filter = Builders<ProductVariant>.Filter.Eq(p => p.Id, id);
            var result = await _productVariants.ReplaceOneAsync(filter, productVariant);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !IsValidObjectId(id))
                return false;

            // Soft delete - mark as inactive instead of actual deletion
            var update = Builders<ProductVariant>.Update
                .Set(p => p.IsActive, false)
                .Set(p => p.UpdatedAt, DateTime.UtcNow);

            var filter = Builders<ProductVariant>.Filter.Eq(p => p.Id, id);
            var result = await _productVariants.UpdateOneAsync(filter, update);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<List<ProductVariant>> GetLowStockVariantsAsync()
        {
            var filter = Builders<ProductVariant>.Filter.And(
                Builders<ProductVariant>.Filter.Eq(p => p.IsActive, true),
                Builders<ProductVariant>.Filter.Where(p => p.StockQuantity <= p.MinimumStock && p.StockQuantity > 0)
            );
            return await _productVariants.Find(filter).ToListAsync();
        }

        public async Task<long> GetTotalCountAsync()
        {
            var filter = Builders<ProductVariant>.Filter.Eq(p => p.IsActive, true);
            return await _productVariants.CountDocumentsAsync(filter);
        }

        // ENHANCED QUERY METHODS FOR NEW FIELDS

        public async Task<List<ProductVariant>> GetByLocationAsync(string location)
        {
            if (string.IsNullOrEmpty(location))
                return new List<ProductVariant>();

            var filter = Builders<ProductVariant>.Filter.And(
                Builders<ProductVariant>.Filter.Eq(v => v.Location, location),
                Builders<ProductVariant>.Filter.Eq(v => v.IsActive, true)
            );

            return await _productVariants.Find(filter).ToListAsync();
        }

        public async Task<List<ProductVariant>> GetExpiringAsync(int daysFromNow = 30)
        {
            var futureDate = DateTime.UtcNow.AddDays(daysFromNow);
            var filter = Builders<ProductVariant>.Filter.And(
                Builders<ProductVariant>.Filter.Gte(v => v.ExpirationDate, DateTime.UtcNow),
                Builders<ProductVariant>.Filter.Lte(v => v.ExpirationDate, futureDate),
                Builders<ProductVariant>.Filter.Eq(v => v.IsActive, true),
                Builders<ProductVariant>.Filter.Ne(v => v.ExpirationDate, null)
            );

            return await _productVariants.Find(filter).ToListAsync();
        }

        public async Task<List<ProductVariant>> GetExpiredAsync()
        {
            var filter = Builders<ProductVariant>.Filter.And(
                Builders<ProductVariant>.Filter.Lt(v => v.ExpirationDate, DateTime.UtcNow),
                Builders<ProductVariant>.Filter.Eq(v => v.IsActive, true),
                Builders<ProductVariant>.Filter.Ne(v => v.ExpirationDate, null)
            );

            return await _productVariants.Find(filter).ToListAsync();
        }

        public async Task<List<ProductVariant>> GetBySupplierAsync(string supplierName)
        {
            if (string.IsNullOrEmpty(supplierName))
                return new List<ProductVariant>();

            var filter = Builders<ProductVariant>.Filter.And(
                Builders<ProductVariant>.Filter.Eq(v => v.SupplierName, supplierName),
                Builders<ProductVariant>.Filter.Eq(v => v.IsActive, true)
            );

            return await _productVariants.Find(filter).ToListAsync();
        }

        public async Task<List<ProductVariant>> GetByBatchNumberAsync(string batchNumber)
        {
            if (string.IsNullOrEmpty(batchNumber))
                return new List<ProductVariant>();

            var filter = Builders<ProductVariant>.Filter.And(
                Builders<ProductVariant>.Filter.Eq(v => v.BatchNumber, batchNumber),
                Builders<ProductVariant>.Filter.Eq(v => v.IsActive, true)
            );

            return await _productVariants.Find(filter).ToListAsync();
        }

        // Helper method to check if string is a valid ObjectId
        private bool IsValidObjectId(string id)
        {
            if (string.IsNullOrEmpty(id))
                return false;

            try
            {
                var objectId = new ObjectId(id);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}