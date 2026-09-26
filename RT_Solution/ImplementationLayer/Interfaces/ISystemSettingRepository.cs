using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface ISystemSettingRepository : IRepository<SystemSetting>
    {
        Task<string> GetSettingValueAsync(string key);
    }
}
