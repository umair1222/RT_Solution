using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class QuotationRepository : Repository<Quotation>, IQuotationRepository
    {
        public QuotationRepository(RetailDbContext context) : base(context) { }

        public async Task<Quotation> GetQuotationWithDetailsAsync(int quotationId)
        {
            return await _context.Quotations
                .Include(q => q.QuotationDetails)
                .ThenInclude(qd => qd.Product)
                .Include(q => q.Customer)
                .FirstOrDefaultAsync(q => q.QuotationId == quotationId);
        }

        public async Task<List<Quotation>> GetQuotationsByCustomerAsync(int customerId)
        {
            return await _context.Quotations
                .Where(q => q.CustomerId == customerId)
                .OrderByDescending(q => q.QuotationDate)
                .ToListAsync();
        }

        public async Task<List<Quotation>> GetExpiredQuotationsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.Quotations
                .Where(q => q.ValidUntil.HasValue && q.ValidUntil < now && q.Status != "Accepted")
                .ToListAsync();
        }

        public async Task<List<Quotation>> GetActiveQuotationsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.Quotations
                .Where(q => q.Status == "Sent" || (q.ValidUntil.HasValue && q.ValidUntil > now))
                .OrderByDescending(q => q.QuotationDate)
                .ToListAsync();
        }
    }
}