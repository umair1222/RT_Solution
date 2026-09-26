using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IStockMovementRepository : IRepository<StockMovement>
    {
        Task<List<StockMovement>> GetMovementsByProductAsync(int productId);
        Task<List<StockMovement>> GetMovementsByLocationAsync(int locationId);
        Task<List<StockMovement>> GetMovementsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}