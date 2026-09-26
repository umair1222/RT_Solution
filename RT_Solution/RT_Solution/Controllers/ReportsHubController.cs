using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RT_Solution.Controllers
{
    public class ReportsHubController : BaseController
    {
        public ReportsHubController(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var all = await _unitOfWork.ReportCatalogs.GetAllAsync();

            // Group by Category, ordered by DisplayOrder within each group
            var grouped = all
                .Where(r => r.IsActive)
                .OrderBy(r => r.Category)
                .ThenBy(r => r.DisplayOrder)
                .GroupBy(r => r.Category)
                .ToDictionary(g => g.Key, g => g.ToList());

            return View(grouped);
        }
    }
}
