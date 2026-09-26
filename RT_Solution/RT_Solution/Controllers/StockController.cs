using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ImplementationLayer.UnitOfWork;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RT_Solution.Controllers
{
    public class StockController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        [BindProperty]
        public string SearchTerm { get; set; }

        [BindProperty]
        public string FilterCategory { get; set; }

        public List<dynamic> Stocks { get; set; } = new();

        public StockController(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Fetch inventory data
                var products = await _unitOfWork.Products.GetAllAsync();
                Stocks = new List<dynamic>(products.Count);

                foreach (var product in products)
                {
                    Stocks.Add(new
                    {
                        product.ProductId,
                        product.ProductName,
                        product.Sku,
                       // product.CurrentStock,
                        product.ReorderLevel,
                      //  product.MaxStock,
                        product.SellingPrice,
                       // Status = product.CurrentStock <= product.ReorderLevel ? "Low Stock" : "In Stock"
                    });
                }

                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error loading stock: {ex.Message}");
                return View();
            }
        }

        public async Task<IActionResult> OnPostSearchAsync()
        {
            try
            {
                var products = await _unitOfWork.Products.GetAllAsync();

                if (!string.IsNullOrEmpty(SearchTerm))
                {
                    products = products.Where(p =>
                        p.ProductName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                        p.Sku.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                Stocks = new List<dynamic>();
                foreach (var product in products)
                {
                    Stocks.Add(new
                    {
                        product.ProductId,
                        product.ProductName,
                        product.Sku,
                       // product.CurrentStock,
                        product.ReorderLevel,
                     //   product.MaxStock,
                        product.SellingPrice,
                      //  Status = product.CurrentStock <= product.ReorderLevel ? "Low Stock" : "In Stock"
                    });
                }

                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Search error: {ex.Message}");
                return View();
            }
        }
    }
}