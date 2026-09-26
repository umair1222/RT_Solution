using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IQuotationRepository : IRepository<Quotation>
    {
        Task<Quotation> GetQuotationWithDetailsAsync(int quotationId);
        Task<List<Quotation>> GetQuotationsByCustomerAsync(int customerId);
        Task<List<Quotation>> GetExpiredQuotationsAsync();
        Task<List<Quotation>> GetActiveQuotationsAsync();
    }
}