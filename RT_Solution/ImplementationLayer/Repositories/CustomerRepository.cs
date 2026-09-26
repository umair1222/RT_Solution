using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(RetailDbContext context) : base(context) { }

        public async Task<Customer> GetCustomerWithOrdersAsync(int customerId)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }

        public async Task<List<Customer>> GetCustomersByTierAsync(string loyaltyTier)
        {
            return await _context.Customers
                .Where(c => c.LoyaltyTier == loyaltyTier && c.IsActive)
                .OrderByDescending(c => c.LoyaltyPoints)
                .ToListAsync();
        }

        public async Task<List<Customer>> GetActiveCustomersAsync()
        {
            return await _context.Customers
                .Where(c => c.IsActive)
                .OrderBy(c => c.CustomerName)
                .ToListAsync();
        }

        public async Task<Customer> GetByCustomerCodeAsync(string customerCode)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerCode == customerCode);
        }
    }
}