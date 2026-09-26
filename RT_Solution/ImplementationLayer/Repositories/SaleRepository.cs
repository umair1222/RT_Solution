using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class SaleRepository : Repository<Sale>, ISaleRepository
    {
        public SaleRepository(RetailDbContext context) : base(context) { }

        public async Task<Sale?> GetSaleWithDetailsAsync(int saleId)
        {
            return await _context.Sales
                .Include(s => s.SaleDetails)
                .ThenInclude(sd => sd.Product)
                .Include(s => s.Customer)
                .Include(s => s.Location)
                .FirstOrDefaultAsync(s => s.SaleId == saleId);
        }

        public async Task<List<Sale>> GetCustomerSalesAsync(int customerId)
        {
            return await _context.Sales
                .Where(s => s.CustomerId == customerId)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<List<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Sales
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<List<Sale>> GetSalesByStatusAsync(string status)
        {
            return await _context.Sales
                .Where(s => s.Status == status)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }
    }
}
