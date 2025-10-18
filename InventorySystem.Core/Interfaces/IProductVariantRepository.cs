using System.Collections.Generic;
using System.Threading.Tasks;
using InventorySystem.Core.Models;

namespace InventorySystem.Core.Interfaces
{
    public interface IProductVariantRepository
    {
        Task<ProductVariant> GetByIdAsync(string id);
        Task<ProductVariant> GetBySKUAsync(string sku);
        Task<List<ProductVariant>> GetAllAsync();
        Task<List<ProductVariant>> GetActiveAsync();
        Task<List<ProductVariant>> GetByProductIdAsync(string productId);
        Task<List<ProductVariant>> SearchAsync(string searchTerm);
        Task<ProductVariant> CreateAsync(ProductVariant productVariant);
        Task<bool> UpdateAsync(string id, ProductVariant productVariant);
        Task<bool> DeleteAsync(string id);
        Task<List<ProductVariant>> GetLowStockVariantsAsync();
        Task<long> GetTotalCountAsync();
    }
}