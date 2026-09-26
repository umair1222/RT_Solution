using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class SupplierRepository : Repository<Supplier>, ISupplierRepository
    {
        public SupplierRepository(RetailDbContext context) : base(context) { }

        public async Task<Supplier> GetSupplierWithOrdersAsync(int supplierId)
        {
            return await _context.Suppliers
                .Include(s => s.PurchaseOrders)
                .FirstOrDefaultAsync(s => s.SupplierId == supplierId);
        }

        public async Task<List<Supplier>> GetActiveSupplierAsync()
        {
            return await _context.Suppliers
                .Where(s => s.IsActive)
                .OrderBy(s => s.SupplierName)
                .ToListAsync();
        }

        public async Task<Supplier> GetBySupplierCodeAsync(string supplierCode)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierCode == supplierCode);
        }
    }
}