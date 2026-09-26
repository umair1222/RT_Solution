using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface ISaleRepository : IRepository<Sale>
    {
        Task<Sale?> GetSaleWithDetailsAsync(int saleId);
        Task<List<Sale>> GetCustomerSalesAsync(int customerId);
        Task<List<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<Sale>> GetSalesByStatusAsync(string status);
    }
}
