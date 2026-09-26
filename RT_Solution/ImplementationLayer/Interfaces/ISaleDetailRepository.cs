using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface ISaleDetailRepository : IRepository<SaleDetail>
    {
        Task<List<SaleDetail>> GetDetailsBySaleIdAsync(int saleId);
    }
}
