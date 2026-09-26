using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class UnitOfMeasureConversionRepository : Repository<UnitOfMeasureConversion>, IUnitOfMeasureConversionRepository
    {
        public UnitOfMeasureConversionRepository(RetailDbContext context) : base(context) { }
    }
}
