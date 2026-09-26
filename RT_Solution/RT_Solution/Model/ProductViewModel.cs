using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace RT_Solution.Model
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string SKU { get; set; }
        public string CategoryName { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int CurrentStock { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Status { get; set; } = "All";

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public List<ProductViewModel> Products { get; set; } = new();
        public List<CategoryDropdown> Categories { get; set; } = new();
        public int TotalProducts { get; set; }
        public int TotalPages { get; set; }
        public int PageSize = 10;

        public bool IsEditMode = false;

        public decimal Margin => SellingPrice > 0 ? ((SellingPrice - CostPrice) / SellingPrice * 100) : 0;
        public string FormattedMargin => $"{Margin:N1}%";
        public string StockStatus => CurrentStock <= ReorderLevel ? "Low Stock" : "In Stock";
        public string StockStatusClass => CurrentStock <= ReorderLevel ? "text-danger" : "text-success";
    }

    public class CategoryDropdown
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ProductFormModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(100)]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Product code is required")]
        [StringLength(50)]
        public string ProductCode { get; set; }

        [Required(ErrorMessage = "SKU is required")]
        [StringLength(50)]
        public string SKU { get; set; }

        [StringLength(100)]
        public string Barcode { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Cost price is required")]
        [Range(0.01, double.MaxValue)]
        public decimal CostPrice { get; set; }

        [Required(ErrorMessage = "Selling price is required")]
        [Range(0.01, double.MaxValue)]
        public decimal SellingPrice { get; set; }

        [Required(ErrorMessage = "Reorder level is required")]
        [Range(1, int.MaxValue)]
        public int ReorderLevel { get; set; } = 10;

        [Required]
        [Range(1, int.MaxValue)]
        public int MaxStock { get; set; } = 100;

        [StringLength(50)]
        public string UnitOfMeasure { get; set; } = "Piece";

        public bool TrackBatches { get; set; } = true;

        public decimal Margin => SellingPrice > 0 ? ((SellingPrice - CostPrice) / SellingPrice * 100) : 0;
    }

    public class BOMListViewModel
    {
        public int ParentProductId { get; set; }
        public string ParentProductName { get; set; }
        public string ParentProductCode { get; set; }
        public string ParentProductType { get; set; }
        public int ComponentCount { get; set; }
        public decimal TotalCost { get; set; }
    }
}
