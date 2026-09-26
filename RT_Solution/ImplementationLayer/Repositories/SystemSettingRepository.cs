using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class SystemSettingRepository : Repository<SystemSetting>, ISystemSettingRepository
    {
        public SystemSettingRepository(RetailDbContext context) : base(context) { }

        public async Task<string> GetSettingValueAsync(string key)
        {
            var setting = await _dbSet.FirstOrDefaultAsync(s => s.SettingKey == key);
            return setting?.SettingValue ?? string.Empty;
        }
    }
}
