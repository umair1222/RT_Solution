using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<Category> GetCategoryWithProductsAsync(int categoryId);
        Task<List<Category>> GetParentCategoriesAsync();
        Task<List<Category>> GetSubCategoriesAsync(int parentCategoryId);
    }
}