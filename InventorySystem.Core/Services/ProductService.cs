using System.Collections.Generic;
using System.Threading.Tasks;
using InventorySystem.Core.Models;
using InventorySystem.Core.Interfaces;
using System.Linq;

namespace InventorySystem.Core.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Product> GetProductByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<Product> GetProductByBarcodeAsync(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return null;

            return await _productRepository.GetByBarcodeAsync(barcode);
        }

        public async Task<Product> GetProductBySKUAsync(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return null;

            // Search for product by SKU using the search method
            var products = await _productRepository.SearchAsync(sku);
            return products?.FirstOrDefault(p => p.SKU?.Equals(sku, System.StringComparison.OrdinalIgnoreCase) == true);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<List<Product>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllProductsAsync();

            return await _productRepository.SearchAsync(searchTerm);
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            // Basic validation
            if (product == null || string.IsNullOrWhiteSpace(product.Barcode))
                return null;

            // Check if barcode already exists
            var existingProduct = await _productRepository.GetByBarcodeAsync(product.Barcode);
            if (existingProduct != null)
                return null;

            return await _productRepository.CreateAsync(product);
        }

        public async Task<bool> UpdateProductAsync(string id, Product product)
        {
            if (string.IsNullOrWhiteSpace(id) || product == null)
                return false;

            product.UpdatedAt = System.DateTime.UtcNow;
            return await _productRepository.UpdateAsync(id, product);
        }

        public async Task<bool> DeleteProductAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;

            return await _productRepository.DeleteAsync(id);
        }

        public async Task<List<Product>> GetLowStockProductsAsync()
        {
            return await _productRepository.GetLowStockProductsAsync();
        }

        public async Task<Dashboard> GetDashboardDataAsync()
        {
            var allProducts = await GetAllProductsAsync();
            var lowStockProducts = await GetLowStockProductsAsync();

            return new Dashboard
            {
                TotalProducts = allProducts.Count,
                LowStockCount = lowStockProducts.Count,
                OutOfStockCount = allProducts.Where(p => p.Quantity == 0).Count(),
                TotalValue = allProducts.Sum(p => p.Price * p.Quantity)
            };
        }
    }

    public class Dashboard
    {
        public int TotalProducts { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public decimal TotalValue { get; set; }
    }
}