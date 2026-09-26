using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface ILocationRepository : IRepository<Location>
    {
        Task<Location> GetLocationWithInventoryAsync(int locationId);
        Task<List<Location>> GetActiveLocationsAsync();
        Task<Location> GetByLocationCodeAsync(string locationCode);
    }
}