using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventorySystem.Core.Models;
using InventorySystem.Core.Interfaces;
using MongoDB.Bson;

namespace InventorySystem.Data.Repositories
{
    public class InMemoryProductVariantRepository : IProductVariantRepository
    {
        private readonly List<ProductVariant> _productVariants;

        public InMemoryProductVariantRepository()
        {
            _productVariants = new List<ProductVariant>
            {
                new ProductVariant
                {
                    Id = "68b695a34b13cb11a46b249d",
                    ProductId = "68b695a24b13cb11a46b2495",
                    VariantName = "Hydrating Serum - 30ml",
                    Size = "30ml",
                    Color = "Clear",
                    SKU = "HS-30ML-001",
                    Price = 29.99m,
                    StockQuantity = 0,
                    MinimumStock = 10,
                    Weight = 0.05m,
                    Dimensions = "3x3x8 cm",
                    VariantImg = "https://images.unsplash.com/photo-1620916566398-39f1143ab7be?w=400&h=400&fit=crop",
                    Location = "Warehouse A - Shelf 3",
                    BatchNumber = "HS-2024-001",
                    SupplierName = "Beauty Essentials Co.",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new ProductVariant
                {
                    Id = "68b695a34b13cb11a46b249e",
                    ProductId = "68b695a24b13cb11a46b2495",
                    VariantName = "Hydrating Serum - 50ml",
                    Size = "50ml",
                    Color = "Clear",
                    SKU = "HS-50ML-002",
                    Price = 45.99m,
                    StockQuantity = 25,
                    MinimumStock = 5,
                    Weight = 0.08m,
                    Dimensions = "4x4x10 cm",
                    VariantImg = "https://images.unsplash.com/photo-1620916566398-39f1143ab7be?w=400&h=400&fit=crop",
                    Location = "Warehouse A - Shelf 3",
                    BatchNumber = "HS-2024-002",
                    SupplierName = "Beauty Essentials Co.",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new ProductVariant
                {
                    Id = "68b695a34b13cb11a46b249f",
                    ProductId = "68b695a24b13cb11a46b2496",
                    VariantName = "Moisturizing Cream - 100ml",
                    Size = "100ml",
                    Color = "White",
                    SKU = "MS-100ML-003",
                    Price = 35.50m,
                    StockQuantity = 3,
                    MinimumStock = 8,
                    Weight = 0.12m,
                    Dimensions = "5x5x6 cm",
                    VariantImg = "https://images.unsplash.com/photo-1556228578-0d85b1a4d571?w=400&h=400&fit=crop",
                    Location = "Warehouse B - Shelf 1",
                    BatchNumber = "MS-2024-003",
                    SupplierName = "Skincare Plus Ltd.",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new ProductVariant
                {
                    Id = "68b695a34b13cb11a46b24a0",
                    ProductId = "68b695a24b13cb11a46b2497",
                    VariantName = "Cleansing Solution - 200ml",
                    Size = "200ml",
                    Color = "Clear",
                    SKU = "CS-200ML-004",
                    Price = 22.99m,
                    StockQuantity = 50,
                    MinimumStock = 15,
                    Weight = 0.25m,
                    Dimensions = "6x6x12 cm",
                    VariantImg = "https://images.unsplash.com/photo-1571781926291-c477ebfd024b?w=400&h=400&fit=crop",
                    Location = "Warehouse A - Shelf 5",
                    BatchNumber = "CS-2024-004",
                    SupplierName = "Clean Beauty Inc.",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new ProductVariant
                {
                    Id = "68b695a34b13cb11a46b24a1",
                    ProductId = "68b695a24b13cb11a46b2498",
                    VariantName = "Sunscreen Protection - 15ml",
                    Size = "15ml",
                    Color = "White",
                    SKU = "SP-15ML-005",
                    Price = 18.75m,
                    StockQuantity = 0,
                    MinimumStock = 20,
                    Weight = 0.02m,
                    Dimensions = "2x2x6 cm",
                    VariantImg = "https://images.unsplash.com/photo-1608248597279-f99d160bfcbc?w=400&h=400&fit=crop",
                    Location = "Warehouse C - Shelf 2",
                    BatchNumber = "SP-2024-005",
                    SupplierName = "Sun Safe Products",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            System.Diagnostics.Debug.WriteLine($"InMemoryProductVariantRepository initialized with {_productVariants.Count} variants");
        }

        public Task<ProductVariant> GetByIdAsync(string id)
        {
            var variant = _productVariants.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(variant);
        }

        public Task<ProductVariant> GetBySKUAsync(string sku)
        {
            System.Diagnostics.Debug.WriteLine($"InMemory: Searching for SKU: {sku}");
            var variant = _productVariants.FirstOrDefault(p => p.SKU == sku && p.IsActive);
            System.Diagnostics.Debug.WriteLine($"InMemory: Found variant: {variant?.VariantName ?? "NULL"}");
            return Task.FromResult(variant);
        }

        public Task<List<ProductVariant>> GetAllAsync()
        {
            return Task.FromResult(_productVariants.ToList());
        }

        public Task<List<ProductVariant>> GetActiveAsync()
        {
            var activeVariants = _productVariants.Where(p => p.IsActive).ToList();
            return Task.FromResult(activeVariants);
        }

        public Task<List<ProductVariant>> GetByProductIdAsync(string productId)
        {
            var variants = _productVariants.Where(p => p.ProductId == productId && p.IsActive).ToList();
            return Task.FromResult(variants);
        }

        public Task<List<ProductVariant>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetActiveAsync();

            var results = _productVariants.Where(p => p.IsActive &&
                (p.VariantName.ToLower().Contains(searchTerm.ToLower()) ||
                 p.SKU.ToLower().Contains(searchTerm.ToLower()) ||
                 p.Size.ToLower().Contains(searchTerm.ToLower()) ||
                 p.Color.ToLower().Contains(searchTerm.ToLower()))).ToList();

            return Task.FromResult(results);
        }

        public Task<ProductVariant> CreateAsync(ProductVariant productVariant)
        {
            productVariant.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            productVariant.CreatedAt = DateTime.UtcNow;
            productVariant.UpdatedAt = DateTime.UtcNow;
            productVariant.IsActive = true;

            _productVariants.Add(productVariant);
            return Task.FromResult(productVariant);
        }

        public Task<bool> UpdateAsync(string id, ProductVariant productVariant)
        {
            var existingVariant = _productVariants.FirstOrDefault(p => p.Id == id);
            if (existingVariant == null)
                return Task.FromResult(false);

            existingVariant.VariantName = productVariant.VariantName;
            existingVariant.Size = productVariant.Size;
            existingVariant.Color = productVariant.Color;
            existingVariant.SKU = productVariant.SKU;
            existingVariant.Price = productVariant.Price;
            existingVariant.StockQuantity = productVariant.StockQuantity;
            existingVariant.MinimumStock = productVariant.MinimumStock;
            existingVariant.Weight = productVariant.Weight;
            existingVariant.Dimensions = productVariant.Dimensions;
            existingVariant.VariantImg = productVariant.VariantImg;
            existingVariant.Location = productVariant.Location;
            existingVariant.BatchNumber = productVariant.BatchNumber;
            existingVariant.SupplierName = productVariant.SupplierName;
            existingVariant.LastStockIn = productVariant.LastStockIn;
            existingVariant.LastStockOut = productVariant.LastStockOut;
            existingVariant.StockMovements = productVariant.StockMovements;
            existingVariant.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(string id)
        {
            var variant = _productVariants.FirstOrDefault(p => p.Id == id);
            if (variant == null)
                return Task.FromResult(false);

            variant.IsActive = false;
            variant.UpdatedAt = DateTime.UtcNow;
            return Task.FromResult(true);
        }

        public Task<List<ProductVariant>> GetLowStockVariantsAsync()
        {
            var lowStockVariants = _productVariants
                .Where(p => p.IsActive && p.StockQuantity <= p.MinimumStock && p.StockQuantity > 0)
                .ToList();
            return Task.FromResult(lowStockVariants);
        }

        public Task<long> GetTotalCountAsync()
        {
            var count = (long)_productVariants.Count(p => p.IsActive);
            return Task.FromResult(count);
        }
    }
}