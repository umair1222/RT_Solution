using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RT_Solution.Model
{
    public class StockModel
    {
        [BindProperty]
        public string SearchTerm { get; set; }

        [BindProperty]
        public string FilterCategory { get; set; }

        public List<dynamic> Stocks { get; set; } = new();
    }
}
