using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RT_Solution.Model
{
    public class SalesModel
    {
        public List<dynamic> SalesOrders { get; set; } = new();
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }

    }
}
