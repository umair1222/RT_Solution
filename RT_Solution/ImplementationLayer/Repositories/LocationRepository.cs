using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class LocationRepository : Repository<Location>, ILocationRepository
    {
        public LocationRepository(RetailDbContext context) : base(context) { }

        public async Task<Location> GetLocationWithInventoryAsync(int locationId)
        {
            return await _context.Locations
                .Include(l => l.Inventories)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(l => l.LocationId == locationId);
        }

        public async Task<List<Location>> GetActiveLocationsAsync()
        {
            return await _context.Locations
                .Where(l => l.IsActive)
                .OrderBy(l => l.LocationName)
                .ToListAsync();
        }

        public async Task<Location> GetByLocationCodeAsync(string locationCode)
        {
            return await _context.Locations
                .FirstOrDefaultAsync(l => l.LocationCode == locationCode);
        }
    }
}