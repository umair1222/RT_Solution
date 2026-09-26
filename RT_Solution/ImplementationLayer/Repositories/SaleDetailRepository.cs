using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class SaleDetailRepository : Repository<SaleDetail>, ISaleDetailRepository
    {
        public SaleDetailRepository(RetailDbContext context) : base(context) { }

        public async Task<List<SaleDetail>> GetDetailsBySaleIdAsync(int saleId)
        {
            //return await _context.SalesOrderDetails
            //    //.Where(sd => sd.SaleId == saleId)
            //    .Include(sd => sd.Product)
            //    .ToListAsync();

            return null;
        }
    }
}
