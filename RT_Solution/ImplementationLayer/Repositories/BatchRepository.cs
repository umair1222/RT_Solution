using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class BatchRepository : Repository<ProductBatch>, IBatchRepository
    {
        public BatchRepository(RetailDbContext context) : base(context) { }

        public async Task<List<ProductBatch>> GetActiveBatchesAsync(int productId)
        {
            return await _context.ProductBatches
                .Where(b => b.ProductId == productId && b.Status == "Active")
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync();
        }

        public async Task<List<ProductBatch>> GetExpiredBatchesAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.ProductBatches
                .Where(b => b.ExpiryDate.HasValue && b.ExpiryDate < now)
                .ToListAsync();
        }

        public async Task<ProductBatch> GetBatchWithInventoriesAsync(int batchId)
        {
            return await _context.ProductBatches
                .Include(b => b.BatchInventories)
                .ThenInclude(bi => bi.Location)
                .Include(b => b.Product)
                .FirstOrDefaultAsync(b => b.BatchId == batchId);
        }

        public async Task<List<ProductBatch>> GetBatchesExpiringWithinDaysAsync(int days)
        {
            var warningDate = DateTime.UtcNow.AddDays(days);
            return await _context.ProductBatches
                .Where(b => b.ExpiryDate.HasValue && 
                            b.ExpiryDate <= warningDate && 
                            b.ExpiryDate > DateTime.UtcNow &&
                            b.Status == "Active")
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync();
        }
    }
}