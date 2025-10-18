using System.Collections.Generic;
using System.Threading.Tasks;
using InventorySystem.Core.Models;

namespace InventorySystem.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<Product> GetByBarcodeAsync(string barcode);
        Task<Product> GetByIdAsync(string id);
        Task<List<Product>> GetAllAsync();
        Task<List<Product>> SearchAsync(string searchTerm);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(string id, Product product);
        Task<bool> DeleteAsync(string id);
        Task<List<Product>> GetLowStockProductsAsync(int threshold = 5);
        Task<long> GetTotalCountAsync();
    }
}