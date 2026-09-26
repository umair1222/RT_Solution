using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer> GetCustomerWithOrdersAsync(int customerId);
        Task<List<Customer>> GetCustomersByTierAsync(string loyaltyTier);
        Task<List<Customer>> GetActiveCustomersAsync();
        Task<Customer> GetByCustomerCodeAsync(string customerCode);
    }
}