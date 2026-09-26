using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace RT_Solution.Model
{
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveCustomers { get; set; }
        public int CategoryId { get; set; }
        
        public int LowStockItems { get; set; }
        public int MonthlyGrowth { get; set; }
        public string SearchTerm { get; set; }
        public string Status { get; set; }
        public int TotalProducts { get; set; }
        public int TotalPages { get; set; }
        public int PageSize = 10;

        public bool IsEditMode = false;

        public int PageNumber { get; set; } = 1;

        public List<ProductView> TopProducts { get; set; } = new();
        public List<SaleOrderView> RecentOrders { get; set; } = new();
        public List<Categories> Categories { get; set; } = new();
        public List<ProductViewModel> Products { get; set; } = new();
        

    }
    public class Categories
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class ProductView
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int SalesCount { get; set; }
        public decimal? TotalRevenue { get; set; }
        public bool IsActive { get; set; }
    }
    public class SaleOrderView
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; } = null!;
        public decimal FinalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; } = null!;
    }
}
