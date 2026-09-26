using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByUsernameAsync(string username);
        Task<List<User>> GetUsersByRoleAsync(string role);
        Task<List<User>> GetActiveUsersAsync();
    }
}