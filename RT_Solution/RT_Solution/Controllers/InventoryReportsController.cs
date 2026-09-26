using Microsoft.AspNetCore.Mvc;
using Microsoft.Reporting.NETCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using ImplementationLayer.UnitOfWork;
using DataBaseLayer.Models;

namespace RT_Solution.Controllers
{
    public class InventoryReportsController : BaseController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public InventoryReportsController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment) : base(unitOfWork)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetLocations()
        {
            var locations = await _unitOfWork.Locations.GetAllAsync();
            var list = locations
                .Where(l => l.IsActive)
                .OrderBy(l => l.LocationName)
                .Select(l => new { l.LocationId, l.LocationName })
                .ToList();
            return Json(list);
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var list = categories
                .OrderBy(c => c.CategoryName)
                .Select(c => new { c.CategoryId, c.CategoryName })
                .ToList();
            return Json(list);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var list = products
                .Where(p => p.IsActive)
                .OrderBy(p => p.ProductName)
                .Select(p => new { p.ProductId, p.ProductName, p.Sku })
                .ToList();
            return Json(list);
        }

        [HttpGet]
        public async Task<IActionResult> GetReport(string reportType, int? locationId, int? categoryId, int? productId, string? startDate, string? endDate, int? thresholdDays, string? expiryStatus)
        {
            try
            {
                LocalReport localReport = new LocalReport();
                string rdlcPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Reports", $"{reportType}.rdlc");

                if (!System.IO.File.Exists(rdlcPath))
                {
                    return NotFound($"Report definition file not found: {reportType}.rdlc");
                }

                localReport.ReportPath = rdlcPath;
                localReport.EnableExternalImages = true;

                var locations = await _unitOfWork.Locations.GetAllAsync();
                var categories = await _unitOfWork.Categories.GetAllAsync();

                string locationText = "All Locations";
                if (locationId.HasValue && locationId > 0)
                {
                    var loc = locations.FirstOrDefault(l => l.LocationId == locationId.Value);
                    if (loc != null) locationText = loc.LocationName;
                }

                string categoryText = "All Categories";
                if (categoryId.HasValue && categoryId > 0)
                {
                    var cat = categories.FirstOrDefault(c => c.CategoryId == categoryId.Value);
                    if (cat != null) categoryText = cat.CategoryName;
                }

                if (reportType == "StockStatus")
                {
                    var data = await GenerateStockStatusData(locationId, categoryId);
                    localReport.DataSources.Add(new ReportDataSource("StockStatusDS", data));
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("LocationFilter", locationText),
                        new ReportParameter("CategoryFilter", categoryText),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else if (reportType == "StockMovement")
                {
                    if (!productId.HasValue || productId == 0)
                    {
                        return BadRequest("Product must be selected for the ledger report.");
                    }

                    var product = await _unitOfWork.Products.GetByIdAsync(productId.Value);
                    if (product == null) return NotFound("Product not found");

                    DateTime start = string.IsNullOrEmpty(startDate) ? DateTime.Today.AddDays(-30) : DateTime.Parse(startDate);
                    DateTime end = string.IsNullOrEmpty(endDate) ? DateTime.Today.AddHours(23).AddMinutes(59).AddSeconds(59) : DateTime.Parse(endDate).AddHours(23).AddMinutes(59).AddSeconds(59);

                    var data = await GenerateStockMovementData(productId.Value, locationId, start, end);
                    localReport.DataSources.Add(new ReportDataSource("StockMovementDS", data));
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("ProductName", product.ProductName),
                        new ReportParameter("SKU", product.Sku),
                        new ReportParameter("LocationName", locationText),
                        new ReportParameter("Period", $"Period: {start:dd/MM/yyyy} To {end:dd/MM/yyyy}"),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else if (reportType == "LowStock")
                {
                    var data = await GenerateLowStockData(locationId, categoryId);
                    localReport.DataSources.Add(new ReportDataSource("LowStockDS", data));
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("LocationFilter", locationText),
                        new ReportParameter("CategoryFilter", categoryText),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else if (reportType == "BatchExpiry")
                {
                    var data = await GenerateBatchExpiryData(locationId, thresholdDays, expiryStatus);
                    localReport.DataSources.Add(new ReportDataSource("BatchExpiryDS", data));
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("LocationFilter", locationText),
                        new ReportParameter("ThresholdDays", thresholdDays.HasValue ? $"{thresholdDays.Value} Days" : "No Limit"),
                        new ReportParameter("ExpiryStatusFilter", string.IsNullOrEmpty(expiryStatus) ? "All" : expiryStatus),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else
                {
                    return BadRequest("Invalid report type.");
                }

                // Load company details dynamically and add them to report parameters
                var company = (await _unitOfWork.Companies.GetAllAsync()).FirstOrDefault() 
                    ?? new Company { CompanyName = "Default Company", CompanyCode = "COMP01" };
                
                string logoUrl = " ";
                if (!string.IsNullOrEmpty(company.LogoUrl))
                {
                    if (company.LogoUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        logoUrl = company.LogoUrl;
                    }
                    else
                    {
                        var relativePath = company.LogoUrl.Replace("~/", "").TrimStart('/');
                        var physicalPath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);
                        if (System.IO.File.Exists(physicalPath))
                        {
                            logoUrl = new Uri(physicalPath).AbsoluteUri;
                        }
                    }
                }

                localReport.SetParameters(new ReportParameter[] {
                    new ReportParameter("CompanyName", company.CompanyName),
                    new ReportParameter("CompanyAddress", company.Address ?? ""),
                    new ReportParameter("CompanyPhone", company.PhoneNumber ?? ""),
                    new ReportParameter("CompanyEmail", company.Email ?? ""),
                    new ReportParameter("CompanyLogoUrl", logoUrl)
                });

                byte[] pdfBytes = localReport.Render("PDF");
                return File(pdfBytes, "application/pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error while generating report: {ex.Message} {ex.InnerException?.Message}");
            }
        }

        #region Data Generation Helpers

        private async Task<List<StockStatusReportModel>> GenerateStockStatusData(int? locationId, int? categoryId)
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var locations = await _unitOfWork.Locations.GetAllAsync();
            var inventories = await _unitOfWork.Inventories.GetAllAsync();

            var data = (from p in products
                        join c in categories on p.CategoryId equals c.CategoryId
                        join i in inventories on p.ProductId equals i.ProductId
                        join l in locations on i.LocationId equals l.LocationId
                        where p.IsActive && l.IsActive
                        select new StockStatusReportModel
                        {
                            ProductCode = p.ProductCode,
                            ProductName = p.ProductName,
                            Sku = p.Sku,
                            CategoryName = c.CategoryName,
                            LocationName = l.LocationName,
                            TotalQuantity = i.TotalQuantity,
                            CostPrice = p.CostPrice,
                            SellingPrice = p.SellingPrice,
                            TotalCostValue = i.TotalQuantity * p.CostPrice,
                            TotalRetailValue = i.TotalQuantity * p.SellingPrice,
                            CategoryId = p.CategoryId,
                            LocationId = i.LocationId
                        }).ToList();

            if (locationId.HasValue && locationId > 0)
            {
                data = data.Where(d => d.LocationId == locationId.Value).ToList();
            }
            if (categoryId.HasValue && categoryId > 0)
            {
                data = data.Where(d => d.CategoryId == categoryId.Value).ToList();
            }

            return data.OrderBy(d => d.ProductCode).ToList();
        }

        private async Task<List<StockMovementReportModel>> GenerateStockMovementData(int productId, int? locationId, DateTime startDate, DateTime endDate)
        {
            var movements = await _unitOfWork.StockMovements.GetAllAsync();
            var locationMovements = movements
                .Where(m => m.ProductId == productId)
                .ToList();

            if (locationId.HasValue && locationId > 0)
            {
                locationMovements = locationMovements.Where(m => m.LocationId == locationId.Value).ToList();
            }

            // Opening Balance (sum of IN - OUT before startDate)
            var priorMovements = locationMovements.Where(m => m.CreatedAt < startDate).ToList();
            decimal openingBalance = 0;
            foreach (var m in priorMovements)
            {
                if (m.MovementType.Equals("IN", StringComparison.OrdinalIgnoreCase))
                    openingBalance += m.Quantity;
                else if (m.MovementType.Equals("OUT", StringComparison.OrdinalIgnoreCase))
                    openingBalance -= m.Quantity;
            }

            var list = new List<StockMovementReportModel>();
            
            // Add opening balance line
            list.Add(new StockMovementReportModel
            {
                TransactionDate = startDate.ToString("dd/MM/yyyy"),
                MovementType = "System",
                ReferenceNumber = "OB",
                QuantityIn = 0,
                QuantityOut = 0,
                Balance = openingBalance,
                Notes = "Opening Balance"
            });

            decimal runningBalance = openingBalance;
            var periodMovements = locationMovements
                .Where(m => m.CreatedAt >= startDate && m.CreatedAt <= endDate)
                .OrderBy(m => m.CreatedAt)
                .ThenBy(m => m.MovementId)
                .ToList();

            foreach (var m in periodMovements)
            {
                decimal qtyIn = 0;
                decimal qtyOut = 0;
                if (m.MovementType.Equals("IN", StringComparison.OrdinalIgnoreCase))
                {
                    qtyIn = m.Quantity;
                    runningBalance += qtyIn;
                }
                else
                {
                    qtyOut = m.Quantity;
                    runningBalance -= qtyOut;
                }

                list.Add(new StockMovementReportModel
                {
                    TransactionDate = m.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                    MovementType = m.MovementType,
                    ReferenceNumber = m.ReferenceNumber ?? "-",
                    QuantityIn = qtyIn,
                    QuantityOut = qtyOut,
                    Balance = runningBalance,
                    Notes = m.Notes ?? "-"
                });
            }

            return list;
        }

        private async Task<List<LowStockReportModel>> GenerateLowStockData(int? locationId, int? categoryId)
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var locations = await _unitOfWork.Locations.GetAllAsync();
            var inventories = await _unitOfWork.Inventories.GetAllAsync();

            var data = (from p in products
                        join c in categories on p.CategoryId equals c.CategoryId
                        join i in inventories on p.ProductId equals i.ProductId
                        join l in locations on i.LocationId equals l.LocationId
                        where p.IsActive && l.IsActive
                        select new LowStockReportModel
                        {
                            ProductCode = p.ProductCode,
                            ProductName = p.ProductName,
                            Sku = p.Sku,
                            CategoryName = c.CategoryName,
                            LocationName = l.LocationName,
                            CurrentQuantity = i.TotalQuantity,
                            ReorderLevel = p.ReorderLevel,
                            UnderStockQuantity = p.ReorderLevel - i.TotalQuantity,
                            CategoryId = p.CategoryId,
                            LocationId = i.LocationId
                        }).Where(x => x.CurrentQuantity <= x.ReorderLevel).ToList();

            if (locationId.HasValue && locationId > 0)
            {
                data = data.Where(d => d.LocationId == locationId.Value).ToList();
            }
            if (categoryId.HasValue && categoryId > 0)
            {
                data = data.Where(d => d.CategoryId == categoryId.Value).ToList();
            }

            return data.OrderBy(d => d.ProductCode).ToList();
        }

        private async Task<List<BatchExpiryReportModel>> GenerateBatchExpiryData(int? locationId, int? thresholdDays, string? expiryStatus)
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var batches = await _unitOfWork.ProductBatches.GetAllAsync();
            var batchInventories = await _unitOfWork.BatchInventories.GetAllAsync();
            var locations = await _unitOfWork.Locations.GetAllAsync();

            var data = (from b in batches
                        join p in products on b.ProductId equals p.ProductId
                        join bi in batchInventories on b.BatchId equals bi.BatchId
                        join l in locations on bi.LocationId equals l.LocationId
                        where p.IsActive && l.IsActive
                        select new BatchExpiryReportModel
                        {
                            ProductCode = p.ProductCode,
                            ProductName = p.ProductName,
                            BatchNumber = b.BatchNumber,
                            ManufacturingDate = b.ManufacturingDate.HasValue ? b.ManufacturingDate.Value.ToString("dd/MM/yyyy") : "-",
                            ExpiryDate = b.ExpiryDate.HasValue ? b.ExpiryDate.Value.ToString("dd/MM/yyyy") : "-",
                            DaysToExpiry = b.ExpiryDate.HasValue ? (b.ExpiryDate.Value - DateTime.Today).Days : 9999,
                            CurrentQuantity = bi.AvailableQuantity + bi.ReservedQuantity + bi.DamagedQuantity,
                            CostPrice = b.CostPriceAtBatch > 0 ? b.CostPriceAtBatch : p.CostPrice,
                            LocationId = bi.LocationId
                        }).ToList();

            foreach (var item in data)
            {
                item.TotalValue = item.CurrentQuantity * item.CostPrice;
                if (item.DaysToExpiry <= 0)
                    item.Status = "Expired";
                else if (item.DaysToExpiry <= 30)
                    item.Status = "Expiring Soon (30d)";
                else if (item.DaysToExpiry <= 90)
                    item.Status = "Expiring Soon (90d)";
                else
                    item.Status = "Safe";
            }

            if (locationId.HasValue && locationId > 0)
            {
                data = data.Where(d => d.LocationId == locationId.Value).ToList();
            }

            if (thresholdDays.HasValue && thresholdDays > 0)
            {
                data = data.Where(d => d.DaysToExpiry <= thresholdDays.Value).ToList();
            }

            if (!string.IsNullOrEmpty(expiryStatus) && expiryStatus != "All")
            {
                if (expiryStatus == "Expired")
                    data = data.Where(d => d.DaysToExpiry <= 0).ToList();
                else if (expiryStatus == "Expiring Soon")
                    data = data.Where(d => d.DaysToExpiry > 0 && d.DaysToExpiry <= 90).ToList();
            }

            return data.OrderBy(d => d.DaysToExpiry).ToList();
        }

        #endregion

        #region Report Models

        public class StockStatusReportModel
        {
            public string ProductCode { get; set; } = null!;
            public string ProductName { get; set; } = null!;
            public string Sku { get; set; } = null!;
            public string CategoryName { get; set; } = null!;
            public string LocationName { get; set; } = null!;
            public decimal TotalQuantity { get; set; }
            public decimal CostPrice { get; set; }
            public decimal TotalCostValue { get; set; }
            public decimal SellingPrice { get; set; }
            public decimal TotalRetailValue { get; set; }
            internal int CategoryId { get; set; }
            internal int LocationId { get; set; }
        }

        public class StockMovementReportModel
        {
            public string TransactionDate { get; set; } = null!;
            public string MovementType { get; set; } = null!;
            public string ReferenceNumber { get; set; } = null!;
            public decimal QuantityIn { get; set; }
            public decimal QuantityOut { get; set; }
            public decimal Balance { get; set; }
            public string Notes { get; set; } = null!;
        }

        public class LowStockReportModel
        {
            public string ProductCode { get; set; } = null!;
            public string ProductName { get; set; } = null!;
            public string Sku { get; set; } = null!;
            public string CategoryName { get; set; } = null!;
            public string LocationName { get; set; } = null!;
            public decimal CurrentQuantity { get; set; }
            public decimal ReorderLevel { get; set; }
            public decimal UnderStockQuantity { get; set; }
            internal int CategoryId { get; set; }
            internal int LocationId { get; set; }
        }

        public class BatchExpiryReportModel
        {
            public string ProductCode { get; set; } = null!;
            public string ProductName { get; set; } = null!;
            public string BatchNumber { get; set; } = null!;
            public string ManufacturingDate { get; set; } = null!;
            public string ExpiryDate { get; set; } = null!;
            public int DaysToExpiry { get; set; }
            public decimal CurrentQuantity { get; set; }
            public decimal CostPrice { get; set; }
            public decimal TotalValue { get; set; }
            public string Status { get; set; } = null!;
            internal int LocationId { get; set; }
        }

        #endregion

        // ═══════════════════════════════════════════════════════════
        // SALES & PURCHASE REPORTS  (moved from SalesPurchaseReportsController)
        // ═══════════════════════════════════════════════════════════

        #region Sales & Purchase Reports — Actions

        [HttpGet]
        public IActionResult SalesPurchaseIndex()
        {
            return View("~/Views/SalesPurchaseReports/Index.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesPurchaseReport(string reportType, int? year, string? targetMonth, string? asOfDate)
        {
            try
            {
                LocalReport localReport = new LocalReport();
                string rdlcPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Reports", $"{reportType}.rdlc");

                if (!System.IO.File.Exists(rdlcPath))
                    return NotFound($"Report definition file not found: {reportType}.rdlc");

                localReport.ReportPath = rdlcPath;
                localReport.EnableExternalImages = true;

                int selectedYear  = year ?? DateTime.Today.Year;
                int selectedMonth = DateTime.Today.Month;

                if (!string.IsNullOrEmpty(targetMonth))
                {
                    var parts = targetMonth.Split('-');
                    if (parts.Length == 2)
                    {
                        int.TryParse(parts[0], out selectedYear);
                        int.TryParse(parts[1], out selectedMonth);
                    }
                }

                if (reportType == "SalesPurchaseMonthlySummary")
                {
                    var data = await GenerateMonthlySummaryData(selectedYear);
                    localReport.DataSources.Add(new ReportDataSource("MonthlySummaryDS", data));
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("Period",    $"Year: {selectedYear}"),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else if (reportType == "MonthlySalesDetail")
                {
                    var data = await GenerateMonthlySalesDetailData(selectedYear, selectedMonth);
                    localReport.DataSources.Add(new ReportDataSource("SalesDetailDS", data));
                    string monthLabel = new DateTime(selectedYear, selectedMonth, 1).ToString("MMMM yyyy");
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("MonthName", monthLabel),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else if (reportType == "MonthlyPurchaseDetail")
                {
                    var data = await GenerateMonthlyPurchaseDetailData(selectedYear, selectedMonth);
                    localReport.DataSources.Add(new ReportDataSource("PurchaseDetailDS", data));
                    string monthLabel = new DateTime(selectedYear, selectedMonth, 1).ToString("MMMM yyyy");
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("MonthName", monthLabel),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else if (reportType == "SupplierPayableAging")
                {
                    DateTime ageDate = string.IsNullOrEmpty(asOfDate) ? DateTime.Today : DateTime.Parse(asOfDate);
                    var data = await GenerateSupplierAgingData(ageDate);
                    localReport.DataSources.Add(new ReportDataSource("SupplierAgingDS", data));
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("AsOfDateLabel", ageDate.ToString("dd/MM/yyyy")),
                        new ReportParameter("PrintDate",     DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else
                {
                    return BadRequest("Invalid Sales & Purchase report type.");
                }

                // Load company details dynamically and add them to report parameters
                var company = (await _unitOfWork.Companies.GetAllAsync()).FirstOrDefault() 
                    ?? new Company { CompanyName = "Default Company", CompanyCode = "COMP01" };
                
                string logoUrl = " ";
                if (!string.IsNullOrEmpty(company.LogoUrl))
                {
                    if (company.LogoUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        logoUrl = company.LogoUrl;
                    }
                    else
                    {
                        var relativePath = company.LogoUrl.Replace("~/", "").TrimStart('/');
                        var physicalPath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);
                        if (System.IO.File.Exists(physicalPath))
                        {
                            logoUrl = new Uri(physicalPath).AbsoluteUri;
                        }
                    }
                }

                localReport.SetParameters(new ReportParameter[] {
                    new ReportParameter("CompanyName", company.CompanyName),
                    new ReportParameter("CompanyAddress", company.Address ?? ""),
                    new ReportParameter("CompanyPhone", company.PhoneNumber ?? ""),
                    new ReportParameter("CompanyEmail", company.Email ?? ""),
                    new ReportParameter("CompanyLogoUrl", logoUrl)
                });

                byte[] pdfBytes = localReport.Render("PDF");
                return File(pdfBytes, "application/pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message} {ex.InnerException?.Message}");
            }
        }

        #endregion

        #region Sales & Purchase Reports — Data Helpers

        private async Task<List<MonthlySummaryReportModel>> GenerateMonthlySummaryData(int year)
        {
            var sales     = await _unitOfWork.Sales.GetAllAsync();
            var purchases = await _unitOfWork.PurchaseInvoices.GetAllAsync();

            var filteredSales     = sales.Where(s => s.SaleDate.Year     == year && s.Status != "Cancelled" && s.Status != "Void").ToList();
            var filteredPurchases = purchases.Where(p => p.InvoiceDate.Year == year && p.Status != "Cancelled" && p.Status != "Void").ToList();

            var result = new List<MonthlySummaryReportModel>();
            for (int month = 1; month <= 12; month++)
            {
                var mSales     = filteredSales.Where(s => s.SaleDate.Month     == month).ToList();
                var mPurchases = filteredPurchases.Where(p => p.InvoiceDate.Month == month).ToList();

                result.Add(new MonthlySummaryReportModel
                {
                    MonthName     = new DateTime(year, month, 1).ToString("MMMM yyyy"),
                    SalesCount    = mSales.Count,
                    SalesAmount   = mSales.Sum(s => s.TotalAmount),
                    PurchaseCount = mPurchases.Count,
                    PurchaseAmount= mPurchases.Sum(p => p.TotalAmount),
                    Difference    = mSales.Sum(s => s.TotalAmount) - mPurchases.Sum(p => p.TotalAmount)
                });
            }
            return result;
        }

        private async Task<List<SalesDetailReportModel>> GenerateMonthlySalesDetailData(int year, int month)
        {
            var sales     = await _unitOfWork.Sales.GetAllAsync();
            var customers = await _unitOfWork.Customers.GetAllAsync();
            var locations = await _unitOfWork.Locations.GetAllAsync();

            var filtered = sales
                .Where(s => s.SaleDate.Year == year && s.SaleDate.Month == month && s.Status != "Cancelled" && s.Status != "Void")
                .OrderBy(s => s.SaleDate).ToList();

            return (from s in filtered
                    join c in customers on s.CustomerId equals c.CustomerId into cs
                    from customer in cs.DefaultIfEmpty()
                    join l in locations on s.LocationId equals l.LocationId into ls
                    from location in ls.DefaultIfEmpty()
                    select new SalesDetailReportModel
                    {
                        SaleNumber    = s.SaleNumber,
                        SaleDate      = s.SaleDate.ToString("dd/MM/yyyy HH:mm"),
                        CustomerName  = customer != null ? customer.CustomerName : "Walk-in Customer",
                        LocationName  = location != null ? location.LocationName : "Default Store",
                        SubTotal      = s.SubTotal,
                        TotalAmount   = s.TotalAmount,
                        Status        = s.Status,
                        PaymentStatus = s.PaymentStatus
                    }).ToList();
        }

        private async Task<List<PurchaseDetailReportModel>> GenerateMonthlyPurchaseDetailData(int year, int month)
        {
            var purchases = await _unitOfWork.PurchaseInvoices.GetAllAsync();
            var suppliers = await _unitOfWork.Suppliers.GetAllAsync();
            var locations = await _unitOfWork.Locations.GetAllAsync();

            var filtered = purchases
                .Where(p => p.InvoiceDate.Year == year && p.InvoiceDate.Month == month && p.Status != "Cancelled" && p.Status != "Void")
                .OrderBy(p => p.InvoiceDate).ToList();

            return (from p in filtered
                    join s in suppliers on p.SupplierId equals s.SupplierId into ss
                    from supplier in ss.DefaultIfEmpty()
                    join l in locations on p.LocationId equals l.LocationId into ls
                    from location in ls.DefaultIfEmpty()
                    select new PurchaseDetailReportModel
                    {
                        InvoiceNumber = p.InvoiceNumber,
                        InvoiceDate   = p.InvoiceDate.ToString("dd/MM/yyyy"),
                        SupplierName  = supplier != null ? supplier.SupplierName : "Default Supplier",
                        LocationName  = location != null ? location.LocationName : "Default Store",
                        TotalAmount   = p.TotalAmount,
                        PaidAmount    = p.PaidAmount ?? 0,
                        Status        = p.Status
                    }).ToList();
        }

        private async Task<List<SupplierAgingReportModel>> GenerateSupplierAgingData(DateTime asOfDate)
        {
            var purchases = await _unitOfWork.PurchaseInvoices.GetAllAsync();
            var suppliers = await _unitOfWork.Suppliers.GetAllAsync();

            var activePurchases = purchases
                .Where(p => p.InvoiceDate.Date <= asOfDate.Date && p.Status != "Cancelled" && p.Status != "Void")
                .ToList();

            var agingData = new List<SupplierAgingReportModel>();
            foreach (var supplier in suppliers)
            {
                var supplierInvoices = activePurchases.Where(p => p.SupplierId == supplier.SupplierId).ToList();
                if (!supplierInvoices.Any()) continue;

                decimal amount0To30 = 0, amount31To60 = 0, amount61To90 = 0, amount91Plus = 0;

                foreach (var invoice in supplierInvoices)
                {
                    decimal outstanding = invoice.TotalAmount - (invoice.PaidAmount ?? 0);
                    if (outstanding <= 0) continue;

                    int daysPassed = (asOfDate.Date - invoice.InvoiceDate.Date).Days;
                    if      (daysPassed <= 30) amount0To30   += outstanding;
                    else if (daysPassed <= 60) amount31To60  += outstanding;
                    else if (daysPassed <= 90) amount61To90  += outstanding;
                    else                       amount91Plus  += outstanding;
                }

                decimal total = amount0To30 + amount31To60 + amount61To90 + amount91Plus;
                if (total > 0)
                    agingData.Add(new SupplierAgingReportModel
                    {
                        SupplierCode     = supplier.SupplierCode,
                        SupplierName     = supplier.SupplierName,
                        Amount0To30      = amount0To30,
                        Amount31To60     = amount31To60,
                        Amount61To90     = amount61To90,
                        Amount91Plus     = amount91Plus,
                        TotalOutstanding = total
                    });
            }
            return agingData.OrderBy(a => a.SupplierName).ToList();
        }

        #endregion

        #region Sales & Purchase Reports — Models

        public class MonthlySummaryReportModel
        {
            public string MonthName      { get; set; } = null!;
            public int    SalesCount     { get; set; }
            public decimal SalesAmount   { get; set; }
            public int    PurchaseCount  { get; set; }
            public decimal PurchaseAmount{ get; set; }
            public decimal Difference    { get; set; }
        }

        public class SalesDetailReportModel
        {
            public string SaleNumber    { get; set; } = null!;
            public string SaleDate      { get; set; } = null!;
            public string CustomerName  { get; set; } = null!;
            public string LocationName  { get; set; } = null!;
            public decimal SubTotal     { get; set; }
            public decimal TotalAmount  { get; set; }
            public string Status        { get; set; } = null!;
            public string PaymentStatus { get; set; } = null!;
        }

        public class PurchaseDetailReportModel
        {
            public string InvoiceNumber { get; set; } = null!;
            public string InvoiceDate   { get; set; } = null!;
            public string SupplierName  { get; set; } = null!;
            public string LocationName  { get; set; } = null!;
            public decimal TotalAmount  { get; set; }
            public decimal PaidAmount   { get; set; }
            public string Status        { get; set; } = null!;
        }

        public class SupplierAgingReportModel
        {
            public string  SupplierCode     { get; set; } = null!;
            public string  SupplierName     { get; set; } = null!;
            public decimal Amount0To30      { get; set; }
            public decimal Amount31To60     { get; set; }
            public decimal Amount61To90     { get; set; }
            public decimal Amount91Plus     { get; set; }
            public decimal TotalOutstanding { get; set; }
        }

        #endregion
    }
}
