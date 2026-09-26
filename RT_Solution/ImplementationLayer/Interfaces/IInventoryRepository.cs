using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IInventoryRepository : IRepository<Inventory>
    {
        Task<Inventory> GetInventoryByProductAndLocationAsync(int productId, int locationId);
        Task<List<Inventory>> GetInventoryByLocationAsync(int locationId);
        Task<List<Inventory>> GetLowStockInventoryAsync(int locationId);
        Task<List<Inventory>> GetAllWithDetailsAsync();
    }
}