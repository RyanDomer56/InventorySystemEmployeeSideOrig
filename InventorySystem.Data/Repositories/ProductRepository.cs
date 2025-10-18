using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using InventorySystem.Core.Models;
using InventorySystem.Core.Interfaces;
using MongoDB.Bson;

namespace InventorySystem.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IMongoCollection<Product> _products;

        public ProductRepository()
        {
            try
            {
                var context = new MongoDbContext();
                var collectionName = ConfigurationManager.AppSettings["ProductsCollection"] ?? "products";
                _products = context.GetCollection<Product>(collectionName);
                
                // Create index on barcode for fast lookups
                CreateIndexes();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MongoDB connection error: {ex.Message}");
                // If MongoDB fails, we'll fall back to in-memory repository
                throw;
            }
        }

        private void CreateIndexes()
        {
            try
            {
                var indexKeysDefinition = Builders<Product>.IndexKeys.Ascending(p => p.Barcode);
                var indexOptions = new CreateIndexOptions { Unique = true };
                _products.Indexes.CreateOne(new CreateIndexModel<Product>(indexKeysDefinition, indexOptions));
            }
            catch (Exception ex)
            {
                // Index might already exist, log if needed
                System.Diagnostics.Debug.WriteLine($"Index creation error: {ex.Message}");
            }
        }

        public async Task<Product> GetByBarcodeAsync(string barcode)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.Barcode, barcode);
            return await _products.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<Product> GetByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !IsValidObjectId(id))
                return null;

            var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
            return await _products.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _products.Find(new BsonDocument()).ToListAsync();
        }

        public async Task<List<Product>> SearchAsync(string searchTerm)
        {
            var filter = Builders<Product>.Filter.Or(
                Builders<Product>.Filter.Regex(p => p.Name, new BsonRegularExpression(searchTerm, "i")),
                Builders<Product>.Filter.Regex(p => p.SKU, new BsonRegularExpression(searchTerm, "i")),
                Builders<Product>.Filter.Regex(p => p.Barcode, new BsonRegularExpression(searchTerm, "i")),
                Builders<Product>.Filter.Regex(p => p.Description, new BsonRegularExpression(searchTerm, "i"))
            );
            return await _products.Find(filter).ToListAsync();
        }

        public async Task<Product> CreateAsync(Product product)
        {
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;
            await _products.InsertOneAsync(product);
            return product;
        }

        public async Task<bool> UpdateAsync(string id, Product product)
        {
            if (string.IsNullOrEmpty(id) || !IsValidObjectId(id))
                return false;

            product.Id = id;
            product.UpdatedAt = DateTime.UtcNow;
            var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
            var result = await _products.ReplaceOneAsync(filter, product);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !IsValidObjectId(id))
                return false;

            var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
            var result = await _products.DeleteOneAsync(filter);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        public async Task<List<Product>> GetLowStockProductsAsync(int threshold = 5)
        {
            var filter = Builders<Product>.Filter.And(
                Builders<Product>.Filter.Lte(p => p.Quantity, threshold),
                Builders<Product>.Filter.Gt(p => p.Quantity, 0)
            );
            return await _products.Find(filter).ToListAsync();
        }

        public async Task<long> GetTotalCountAsync()
        {
            return await _products.CountDocumentsAsync(new BsonDocument());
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