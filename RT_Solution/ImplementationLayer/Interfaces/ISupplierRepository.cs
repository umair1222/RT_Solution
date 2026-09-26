using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface ISupplierRepository : IRepository<Supplier>
    {
        Task<Supplier> GetSupplierWithOrdersAsync(int supplierId);
        Task<List<Supplier>> GetActiveSupplierAsync();
        Task<Supplier> GetBySupplierCodeAsync(string supplierCode);
    }
}