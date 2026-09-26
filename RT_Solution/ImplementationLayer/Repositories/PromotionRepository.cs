using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class PromotionRepository : Repository<Promotion>, IPromotionRepository
    {
        public PromotionRepository(RetailDbContext context) : base(context) { }

        public async Task<List<Promotion>> GetActivePromotionsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.Promotions
                .Where(p => p.IsActive && p.StartDate <= now && p.EndDate >= now)
                .OrderBy(p => p.PromotionName)
                .ToListAsync();
        }

        public async Task<List<Promotion>> GetPromotionsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Promotions
                .Where(p => (p.StartDate >= startDate && p.StartDate <= endDate) ||
                           (p.EndDate >= startDate && p.EndDate <= endDate))
                .OrderBy(p => p.StartDate)
                .ToListAsync();
        }

        public async Task<Promotion> GetByPromotionCodeAsync(string promotionCode)
        {
            return await _context.Promotions
                .FirstOrDefaultAsync(p => p.PromotionCode == promotionCode);
        }
    }
}