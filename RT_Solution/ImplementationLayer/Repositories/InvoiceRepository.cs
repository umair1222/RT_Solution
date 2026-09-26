//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using DataBaseLayer.Models;
//using ImplementationLayer.Interfaces;

//namespace ImplementationLayer.Repositories
//{
//    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
//    {
//        public InvoiceRepository(RetailDbContext context) : base(context) { }

//        public async Task<Invoice> GetInvoiceWithDetailsAsync(int invoiceId)
//        {
//            return await _context.Invoices
//                .Include(i => i.Payments)
//                .Include(i => i.Customer)
//                .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId);
//        }

//        public async Task<List<Invoice>> GetInvoicesByCustomerAsync(int customerId)
//        {
//            return await _context.Invoices
//                .Where(i => i.CustomerId == customerId)
//                .OrderByDescending(i => i.InvoiceDate)
//                .ToListAsync();
//        }

//        public async Task<List<Invoice>> GetInvoicesByDateRangeAsync(DateTime startDate, DateTime endDate)
//        {
//            return await _context.Invoices
//                .Where(i => i.InvoiceDate >= startDate && i.InvoiceDate <= endDate)
//                .OrderByDescending(i => i.InvoiceDate)
//                .ToListAsync();
//        }

//        public async Task<List<Invoice>> GetPendingInvoicesAsync()
//        {
//            return await _context.Invoices
//                .Where(i => i.Status == "Pending" || i.Status == "Overdue")
//                .OrderByDescending(i => i.InvoiceDate)
//                .ToListAsync();
//        }
//    }
//}