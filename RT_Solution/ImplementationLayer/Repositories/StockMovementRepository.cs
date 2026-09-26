using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class StockMovementRepository : Repository<StockMovement>, IStockMovementRepository
    {
        public StockMovementRepository(RetailDbContext context) : base(context) { }

        public async Task<List<StockMovement>> GetMovementsByProductAsync(int productId)
        {
            return await _context.StockMovements
                .Where(sm => sm.ProductId == productId)
                .OrderByDescending(sm => sm.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<StockMovement>> GetMovementsByLocationAsync(int locationId)
        {
            return await _context.StockMovements
                .Where(sm => sm.LocationId == locationId)
                .Include(sm => sm.Product)
                .OrderByDescending(sm => sm.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<StockMovement>> GetMovementsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.StockMovements
                .Where(sm => sm.CreatedAt >= startDate && sm.CreatedAt <= endDate)
                .OrderByDescending(sm => sm.CreatedAt)
                .ToListAsync();
        }
    }
}