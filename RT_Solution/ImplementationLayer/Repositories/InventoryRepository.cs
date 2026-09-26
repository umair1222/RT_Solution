using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class InventoryRepository : Repository<Inventory>, IInventoryRepository
    {
        public InventoryRepository(RetailDbContext context) : base(context) { }

        public async Task<Inventory> GetInventoryByProductAndLocationAsync(int productId, int locationId)
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .Include(i => i.Location)
                .FirstOrDefaultAsync(i => i.ProductId == productId && i.LocationId == locationId);
        }

        public async Task<List<Inventory>> GetInventoryByLocationAsync(int locationId)
        {
            return await _context.Inventories
                .Where(i => i.LocationId == locationId)
                .Include(i => i.Product)
                .OrderBy(i => i.Product.ProductName)
                .ToListAsync();
        }

        public async Task<List<Inventory>> GetLowStockInventoryAsync(int locationId)
        {
            return await _context.Inventories
                .Where(i => i.LocationId == locationId && i.TotalQuantity <= i.Product.ReorderLevel)
                .Include(i => i.Product)
                .OrderBy(i => i.TotalQuantity)
                .ToListAsync();
        }

        public async Task<List<Inventory>> GetAllWithDetailsAsync()
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .Include(i => i.Location)
                .OrderBy(i => i.Product.ProductName)
                .ToListAsync();
        }
    }
}