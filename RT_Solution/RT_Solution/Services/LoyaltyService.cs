using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;

namespace RT_Solution.Services
{
    public interface ILoyaltyService
    {
        Task CalculateLoyaltyPointsAsync(Func<int, Task> reportProgress);
    }

    public class LoyaltyService : ILoyaltyService
    {
        private readonly RetailDbContext _db;

        public LoyaltyService(RetailDbContext db)
        {
            _db = db;
        }

        public async Task CalculateLoyaltyPointsAsync(Func<int, Task> reportProgress)
        {
            await reportProgress(10);
            
            // Execute the stored procedure directly in the database to run all calculations on the database server
            await _db.Database.ExecuteSqlRawAsync("EXEC sp_CalculateLoyaltyPoints");
            
            await reportProgress(100);
        }
    }
}
