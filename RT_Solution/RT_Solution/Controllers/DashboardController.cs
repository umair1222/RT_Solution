using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using RT_Solution.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RT_Solution.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                DashboardViewModel model = new DashboardViewModel();
                // Get dashboard data
                var totalOrders = await _unitOfWork.Sales.CountAsync();
                var orders = await _unitOfWork.Sales.GetAllAsync();
                var totalRevenue = orders.Sum(o => o.TotalAmount);
                var customers = await _unitOfWork.Customers.GetActiveCustomersAsync();
                var lowStockProducts = await _unitOfWork.Products.GetLowStockProductsAsync(10);

                model.TotalOrders = totalOrders;
                model.TotalRevenue = totalRevenue;
                model.ActiveCustomers = customers.Count;
                model.LowStockItems = lowStockProducts.Count;
                model.MonthlyGrowth = 12;

                // Recent orders
                var recentOrders = orders
                    .OrderByDescending(o => o.SaleDate)
                    .Take(5)
                    .Select(o => new SaleOrderView
                    {
                      OrderId=  o.SaleId,
                        OrderNumber=  o.SaleNumber,
                        CustomerName = o.Customer?.CustomerName ?? "N/A",
                        FinalAmount= o.TotalAmount,
                        OrderDate = o.SaleDate,
                        OrderStatus= o.Status
                    })
                    .ToList();

                model.RecentOrders = recentOrders;

                // Top products
                var topProducts = await _unitOfWork.Products.GetAllAsync();
                var topProductsList = topProducts
                    .OrderByDescending(p => p.ProductId)
                    .Take(3)
                    .Select(p => new ProductView
                    {
                       ProductId = p.ProductId,
                      ProductName = p.ProductName,
                      SalesCount = 245,
                      TotalRevenue = p.SellingPrice * 100
                    })
                    .ToList();

                model.TopProducts = topProductsList;

                return View(model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Dashboard Error: {ex.Message}");
                return View();
            }
        }
    }
}