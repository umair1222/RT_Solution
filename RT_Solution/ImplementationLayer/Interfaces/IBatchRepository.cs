using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IBatchRepository : IRepository<ProductBatch>
    {
        Task<List<ProductBatch>> GetActiveBatchesAsync(int productId);
        Task<List<ProductBatch>> GetExpiredBatchesAsync();
        Task<ProductBatch> GetBatchWithInventoriesAsync(int batchId);
        Task<List<ProductBatch>> GetBatchesExpiringWithinDaysAsync(int days);
    }
}