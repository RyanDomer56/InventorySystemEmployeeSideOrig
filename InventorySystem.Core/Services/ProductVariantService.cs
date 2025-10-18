using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventorySystem.Core.Interfaces;
using InventorySystem.Core.Models;

namespace InventorySystem.Core.Services
{
    public class ProductVariantService
    {
        private readonly IProductVariantRepository _productVariantRepository;

        public ProductVariantService(IProductVariantRepository productVariantRepository)
        {
            _productVariantRepository = productVariantRepository ?? throw new ArgumentNullException(nameof(productVariantRepository));
        }

        public async Task<ProductVariant> GetProductVariantByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Product variant ID cannot be empty", nameof(id));

            return await _productVariantRepository.GetByIdAsync(id);
        }

        public async Task<ProductVariant> GetProductVariantBySKUAsync(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("SKU cannot be empty", nameof(sku));

            return await _productVariantRepository.GetBySKUAsync(sku);
        }

        public async Task<List<ProductVariant>> GetAllProductVariantsAsync()
        {
            return await _productVariantRepository.GetActiveAsync();
        }

        public async Task<List<ProductVariant>> SearchProductVariantsAsync(string searchTerm)
        {
            return await _productVariantRepository.SearchAsync(searchTerm);
        }

        public async Task<ProductVariant> CreateProductVariantAsync(ProductVariant productVariant)
        {
            if (productVariant == null)
                throw new ArgumentNullException(nameof(productVariant));

            ValidateProductVariant(productVariant);

            // Check if SKU already exists
            var existingVariant = await _productVariantRepository.GetBySKUAsync(productVariant.SKU);
            if (existingVariant != null)
                throw new InvalidOperationException($"A product variant with SKU '{productVariant.SKU}' already exists");

            return await _productVariantRepository.CreateAsync(productVariant);
        }

        public async Task<bool> UpdateProductVariantAsync(string id, ProductVariant productVariant)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Product variant ID cannot be empty", nameof(id));

            if (productVariant == null)
                throw new ArgumentNullException(nameof(productVariant));

            ValidateProductVariant(productVariant);

            // Check if SKU already exists for a different variant
            var existingVariant = await _productVariantRepository.GetBySKUAsync(productVariant.SKU);
            if (existingVariant != null && existingVariant.Id != id)
                throw new InvalidOperationException($"A product variant with SKU '{productVariant.SKU}' already exists");

            return await _productVariantRepository.UpdateAsync(id, productVariant);
        }

        public async Task<bool> DeleteProductVariantAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Product variant ID cannot be empty", nameof(id));

            return await _productVariantRepository.DeleteAsync(id);
        }

        public async Task<List<ProductVariant>> GetLowStockVariantsAsync()
        {
            return await _productVariantRepository.GetLowStockVariantsAsync();
        }

        public async Task<DashboardData> GetDashboardDataAsync()
        {
            var allVariants = await GetAllProductVariantsAsync();
            var lowStockVariants = await GetLowStockVariantsAsync();

            return new DashboardData
            {
                TotalProducts = allVariants.Count,
                LowStockCount = lowStockVariants.Count,
                OutOfStockCount = allVariants.Count(p => p.StockQuantity == 0),
                TotalValue = allVariants.Sum(p => p.Price * p.StockQuantity)
            };
        }

        public async Task<bool> UpdateStockQuantityAsync(string id, int newQuantity)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Product variant ID cannot be empty", nameof(id));

            if (newQuantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative", nameof(newQuantity));

            var variant = await _productVariantRepository.GetByIdAsync(id);
            if (variant == null)
                return false;

            variant.StockQuantity = newQuantity;
            variant.UpdatedAt = DateTime.UtcNow;

            return await _productVariantRepository.UpdateAsync(id, variant);
        }

        // Enhanced CRUD operations for Employee Features
        public async Task<ProductVariant> StockInAsync(string variantId, int quantity, string employeeId, string employeeName, string batchNumber = null, DateTime? expirationDate = null, string notes = "")
        {
            var variant = await _productVariantRepository.GetByIdAsync(variantId);
            if (variant == null) throw new ArgumentException("Product variant not found");

            // Update stock quantity
            variant.StockQuantity += quantity;
            variant.LastStockIn = DateTime.UtcNow;
            variant.UpdatedAt = DateTime.UtcNow;

            // Update batch and expiration if provided
            if (!string.IsNullOrEmpty(batchNumber))
                variant.BatchNumber = batchNumber;
            
            if (expirationDate.HasValue)
                variant.ExpirationDate = expirationDate.Value;

            // Add stock movement record
            variant.StockMovements.Add(new StockMovement
            {
                MovementType = "StockIn",
                Quantity = quantity,
                ToLocation = variant.Location,
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                Reason = "Receiving",
                Notes = notes,
                BatchNumber = batchNumber,
                ExpirationDate = expirationDate,
                Timestamp = DateTime.UtcNow
            });

            await _productVariantRepository.UpdateAsync(variantId, variant);
            return variant;
        }

        public async Task<ProductVariant> StockOutAsync(string variantId, int quantity, string employeeId, string employeeName, string reason = "Sale", string notes = "")
        {
            var variant = await _productVariantRepository.GetByIdAsync(variantId);
            if (variant == null) throw new ArgumentException("Product variant not found");
            if (variant.StockQuantity < quantity) throw new InvalidOperationException("Insufficient stock");

            // Update stock quantity
            variant.StockQuantity -= quantity;
            variant.LastStockOut = DateTime.UtcNow;
            variant.UpdatedAt = DateTime.UtcNow;

            // Add stock movement record
            variant.StockMovements.Add(new StockMovement
            {
                MovementType = "StockOut",
                Quantity = -quantity, // Negative for stock out
                FromLocation = variant.Location,
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                Reason = reason,
                Notes = notes,
                Timestamp = DateTime.UtcNow
            });

            await _productVariantRepository.UpdateAsync(variantId, variant);
            return variant;
        }

        public async Task<ProductVariant> TransferLocationAsync(string variantId, string newLocation, string employeeId, string employeeName, string notes = "")
        {
            var variant = await _productVariantRepository.GetByIdAsync(variantId);
            if (variant == null) throw new ArgumentException("Product variant not found");

            var oldLocation = variant.Location;
            variant.Location = newLocation;
            variant.UpdatedAt = DateTime.UtcNow;

            // Add stock movement record
            variant.StockMovements.Add(new StockMovement
            {
                MovementType = "Transfer",
                Quantity = 0, // No quantity change in transfer
                FromLocation = oldLocation,
                ToLocation = newLocation,
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                Reason = "Location Transfer",
                Notes = notes,
                Timestamp = DateTime.UtcNow
            });

            await _productVariantRepository.UpdateAsync(variantId, variant);
            return variant;
        }

        public async Task<ProductVariant> AdjustStockAsync(string variantId, int newQuantity, string employeeId, string employeeName, string reason, string notes = "")
        {
            var variant = await _productVariantRepository.GetByIdAsync(variantId);
            if (variant == null) throw new ArgumentException("Product variant not found");

            var oldQuantity = variant.StockQuantity;
            var difference = newQuantity - oldQuantity;
            
            variant.StockQuantity = newQuantity;
            variant.UpdatedAt = DateTime.UtcNow;

            // Add stock movement record
            variant.StockMovements.Add(new StockMovement
            {
                MovementType = "Adjustment",
                Quantity = difference,
                ToLocation = variant.Location,
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                Reason = reason,
                Notes = $"Adjusted from {oldQuantity} to {newQuantity}. {notes}",
                Timestamp = DateTime.UtcNow
            });

            await _productVariantRepository.UpdateAsync(variantId, variant);
            return variant;
        }

        public async Task<List<ProductVariant>> GetExpiringProductsAsync(int daysFromNow = 30)
        {
            var allVariants = await _productVariantRepository.GetActiveAsync();
            return allVariants.Where(v => v.ExpirationDate.HasValue && 
                                          v.ExpirationDate.Value <= DateTime.UtcNow.AddDays(daysFromNow) &&
                                          v.ExpirationDate.Value > DateTime.UtcNow).ToList();
        }

        public async Task<List<ProductVariant>> GetExpiredProductsAsync()
        {
            var allVariants = await _productVariantRepository.GetActiveAsync();
            return allVariants.Where(v => v.ExpirationDate.HasValue && 
                                          v.ExpirationDate.Value <= DateTime.UtcNow).ToList();
        }

        public async Task<List<ProductVariant>> GetProductsByLocationAsync(string location)
        {
            var allVariants = await _productVariantRepository.GetActiveAsync();
            return allVariants.Where(v => v.Location != null && 
                                          v.Location.Equals(location, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public async Task<List<StockMovement>> GetStockMovementHistoryAsync(string variantId)
        {
            var variant = await _productVariantRepository.GetByIdAsync(variantId);
            return variant?.StockMovements ?? new List<StockMovement>();
        }

        private void ValidateProductVariant(ProductVariant productVariant)
        {
            if (string.IsNullOrWhiteSpace(productVariant.VariantName))
                throw new ArgumentException("Variant name is required", nameof(productVariant.VariantName));

            if (string.IsNullOrWhiteSpace(productVariant.SKU))
                throw new ArgumentException("SKU is required", nameof(productVariant.SKU));

            if (productVariant.Price < 0)
                throw new ArgumentException("Price cannot be negative", nameof(productVariant.Price));

            if (productVariant.StockQuantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative", nameof(productVariant.StockQuantity));

            if (productVariant.MinimumStock < 0)
                throw new ArgumentException("Minimum stock cannot be negative", nameof(productVariant.MinimumStock));
        }
    }

    public class DashboardData
    {
        public int TotalProducts { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public decimal TotalValue { get; set; }
    }
}