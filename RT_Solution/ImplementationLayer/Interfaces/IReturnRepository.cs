using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IReturnRepository : IRepository<Return>
    {
        Task<Return> GetReturnWithDetailsAsync(int returnId);
        Task<List<Return>> GetReturnsBySaleAsync(int saleId);
        Task<List<Return>> GetReturnsByCustomerAsync(int customerId);
        Task<List<Return>> GetPendingReturnsAsync();
    }
}