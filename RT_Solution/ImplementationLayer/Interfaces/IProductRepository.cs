using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<List<Product>> GetProductWithBatchesAsync(int productId);
        Task<Product> GetProductWithInventoryAsync(int productId);
        Task<List<Product>> GetLowStockProductsAsync(int threshold);
        Task<Product> GetBySKUAsync(string sku);
        Task<List<Product>> GetActiveProductsByCategory(int categoryId);
        Task<Product> GetProductByProductId(int productId);
    }
}