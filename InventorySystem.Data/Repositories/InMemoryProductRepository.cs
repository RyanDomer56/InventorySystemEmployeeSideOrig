using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using InventorySystem.Core.Models;
using InventorySystem.Core.Interfaces;

namespace InventorySystem.Data.Repositories
{
    // Temporary in-memory repository for testing - will be replaced with MongoDB
    public class InMemoryProductRepository : IProductRepository
    {
        private static readonly List<Product> _products = new List<Product>();
        private static bool _initialized = false;

        public InMemoryProductRepository()
        {
            InitializeTestData();
        }

        private void InitializeTestData()
        {
            if (!_initialized)
            {
                _products.AddRange(new List<Product>
                {
                    new Product
                    {
                        Id = "1",
                        Barcode = "123456789012",
                        Name = "Clean Code Book",
                        SKU = "BK-CC-001",
                        Description = "A Handbook of Agile Software Craftsmanship",
                        Quantity = 25,
                        Price = 45.99m,
                        Location = "Warehouse A, Shelf 3-B",
                        Supplier = new Supplier
                        {
                            Name = "Tech Books Inc.",
                            ContactPerson = "John Doe",
                            Phone = "123-456-7890",
                            Email = "john@techbooks.com"
                        }
                    },
                    new Product
                    {
                        Id = "2",
                        Barcode = "987654321098",
                        Name = "Wireless Mouse",
                        SKU = "EL-MS-002",
                        Description = "Ergonomic wireless optical mouse",
                        Quantity = 3,
                        Price = 29.99m,
                        Location = "Warehouse B, Shelf 1-A",
                        Supplier = new Supplier
                        {
                            Name = "Electronics Plus",
                            ContactPerson = "Jane Smith",
                            Phone = "987-654-3210",
                            Email = "jane@electronicsplus.com"
                        }
                    },
                    new Product
                    {
                        Id = "3",
                        Barcode = "555666777888",
                        Name = "Coffee Mug",
                        SKU = "HM-CM-003",
                        Description = "Ceramic coffee mug 12oz",
                        Quantity = 0,
                        Price = 12.50m,
                        Location = "Warehouse C, Shelf 2-C",
                        Supplier = new Supplier
                        {
                            Name = "Home Goods Co.",
                            ContactPerson = "Bob Wilson",
                            Phone = "555-123-4567",
                            Email = "bob@homegoods.com"
                        }
                    },
                    new Product
                    {
                        Id = "4",
                        Barcode = "111222333444",
                        Name = "USB Cable",
                        SKU = "EL-CB-004",
                        Description = "USB-A to USB-C cable 6ft",
                        Quantity = 100,
                        Price = 8.99m,
                        Location = "Warehouse A, Shelf 1-D",
                        Supplier = new Supplier
                        {
                            Name = "Cable World",
                            ContactPerson = "Alice Johnson",
                            Phone = "444-555-6666",
                            Email = "alice@cableworld.com"
                        }
                    },
                    new Product
                    {
                        Id = "5",
                        Barcode = "999888777666",
                        Name = "Bluetooth Headphones",
                        SKU = "AU-BH-005",
                        Description = "Wireless noise-canceling headphones",
                        Quantity = 8,
                        Price = 199.99m,
                        Location = "Warehouse B, Shelf 3-A",
                        Supplier = new Supplier
                        {
                            Name = "Audio Tech Ltd.",
                            ContactPerson = "Mike Brown",
                            Phone = "777-888-9999",
                            Email = "mike@audiotech.com"
                        }
                    }
                });
                _initialized = true;
            }
        }

        public Task<Product> GetByBarcodeAsync(string barcode)
        {
            var product = _products.FirstOrDefault(p => p.Barcode == barcode);
            return Task.FromResult(product);
        }

        public Task<Product> GetByIdAsync(string id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }

        public Task<List<Product>> GetAllAsync()
        {
            return Task.FromResult(new List<Product>(_products));
        }

        public Task<List<Product>> SearchAsync(string searchTerm)
        {
            var results = _products.Where(p =>
                p.Name.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.SKU.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.Barcode.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (p.Description != null && p.Description.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList();

            return Task.FromResult(results);
        }

        public Task<Product> CreateAsync(Product product)
        {
            product.Id = (1000 + _products.Count + 1).ToString();
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;
            _products.Add(product);
            return Task.FromResult(product);
        }

        public Task<bool> UpdateAsync(string id, Product product)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == id);
            if (existingProduct != null)
            {
                var index = _products.IndexOf(existingProduct);
                product.Id = id;
                product.UpdatedAt = DateTime.UtcNow;
                _products[index] = product;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> DeleteAsync(string id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<List<Product>> GetLowStockProductsAsync(int threshold = 5)
        {
            var results = _products.Where(p => p.Quantity <= threshold && p.Quantity > 0).ToList();
            return Task.FromResult(results);
        }

        public Task<long> GetTotalCountAsync()
        {
            return Task.FromResult((long)_products.Count);
        }
    }
}