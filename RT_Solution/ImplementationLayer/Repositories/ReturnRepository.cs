using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class ReturnRepository : Repository<Return>, IReturnRepository
    {
        public ReturnRepository(RetailDbContext context) : base(context) { }

        public async Task<Return> GetReturnWithDetailsAsync(int returnId)
        {
            return await _context.Returns
                .Include(r => r.ReturnDetails)
                    .ThenInclude(rd => rd.Product)
                .Include(r => r.ReturnDetails)
                    .ThenInclude(rd => rd.Batch)
                .Include(r => r.Customer)
                .Include(r => r.Location)
                .Include(r => r.Sale)
                .FirstOrDefaultAsync(r => r.ReturnId == returnId);
        }

        public async Task<List<Return>> GetReturnsBySaleAsync(int saleId)
        {
            return await _context.Returns
                .Where(r => r.SaleId == saleId)
                .OrderByDescending(r => r.ReturnDate)
                .ToListAsync();
        }

        public async Task<List<Return>> GetReturnsByCustomerAsync(int customerId)
        {
            return await _context.Returns
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.ReturnDate)
                .ToListAsync();
        }

        public async Task<List<Return>> GetPendingReturnsAsync()
        {
            return await _context.Returns
                .Where(r => r.ReturnStatus == "Pending" || r.ReturnStatus == "Approved")
                .OrderByDescending(r => r.ReturnDate)
                .ToListAsync();
        }
    }
}