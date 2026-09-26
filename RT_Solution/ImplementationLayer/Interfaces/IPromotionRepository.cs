using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IPromotionRepository : IRepository<Promotion>
    {
        Task<List<Promotion>> GetActivePromotionsAsync();
        Task<List<Promotion>> GetPromotionsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Promotion> GetByPromotionCodeAsync(string promotionCode);
    }
}