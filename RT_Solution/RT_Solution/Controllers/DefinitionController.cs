using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using System;
using RT_Solution.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using MiniExcelLibs;

namespace RT_Solution.Controllers
{
    [Route("[controller]/[action]")]
    public class DefinitionController : BaseController
    {
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly RetailDbContext _dbContext;

        public DefinitionController(IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment, RetailDbContext dbContext)
            : base(unitOfWork)
        {
            _hostEnvironment = hostEnvironment;
            _dbContext = dbContext;
        }

        private async Task PopulateCompanyAndShopViewBag()
        {
            ViewBag.Companies = await _unitOfWork.Companies.GetAllAsync() ?? new List<Company>();
            ViewBag.Shops = await _unitOfWork.Shops.GetAllAsync() ?? new List<Shop>();
        }

        #region Category
        [HttpGet]
        public async Task<IActionResult> CategoryList()
        {
            var data = await _unitOfWork.Categories.GetAllAsync();
            data = data.Where(c => c.ParentCategoryId == null).ToList();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> CategoryForm(int? id)
        {
            await PopulateCompanyAndShopViewBag();
            var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGen;

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.Categories.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            
            var model = new Category { IsActive = true };
            if (autoGen == "true")
            {
                var count = (await _unitOfWork.Categories.GetAllAsync()).Where(c => c.ParentCategoryId == null).Count() + 1;
                model.CategoryCode = $"C-{count:D3}";
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpsertCategory(Category model)
        {
            if (ModelState.IsValid)
            {
                if (model.CategoryId > 0)
                {
                    _unitOfWork.Categories.Update(model);
                }
                else
                {
                    // Check if auto-generation is enabled
                    var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
                    if (autoGen == "true" || string.IsNullOrEmpty(model.CategoryCode) || model.CategoryCode == "AUTO-GENERATED")
                    {
                        var count = (await _unitOfWork.Categories.GetAllAsync()).Where(c => c.ParentCategoryId == null).Count() + 1;
                        model.CategoryCode = $"C-{count:D3}";
                    }

                    model.CreatedAt = DateTime.UtcNow;
                    await _unitOfWork.Categories.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(CategoryList));
            }
            return View("CategoryForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var data = await _unitOfWork.Categories.GetByIdAsync(id);
                if (data != null)
                {
                    _unitOfWork.Categories.Remove(data);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true, message = "Deleted successfully" });
                }
                return Json(new { success = false, message = "Not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region SubCategory
        [HttpGet]
        public async Task<IActionResult> SubCategoryList()
        {
            var allCategories = await _unitOfWork.Categories.GetAllAsync();
            var subCategories = allCategories.Where(c => c.ParentCategoryId != null).ToList();
            
            // To display the parent category name, we can pass a dictionary or use ViewBag
            var parentDict = allCategories.Where(c => c.ParentCategoryId == null)
                                          .ToDictionary(c => c.CategoryId, c => c.CategoryName);
            ViewBag.ParentDict = parentDict;

            return View(subCategories);
        }

        [HttpGet]
        public async Task<IActionResult> SubCategoryForm(int? id)
        {
            await PopulateCompanyAndShopViewBag();
            ViewBag.ParentCategories = await _unitOfWork.Categories.GetParentCategoriesAsync();
            var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGen;

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.Categories.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            
            var model = new Category { IsActive = true };
            if (autoGen == "true")
            {
                var count = (await _unitOfWork.Categories.GetAllAsync()).Where(c => c.ParentCategoryId != null).Count() + 1;
                model.CategoryCode = $"SC-{count:D3}";
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpsertSubCategory(Category model)
        {
            if (ModelState.IsValid)
            {
                if (model.CategoryId > 0)
                {
                    _unitOfWork.Categories.Update(model);
                }
                else
                {
                    // Check if auto-generation is enabled
                    var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
                    if (autoGen == "true" || string.IsNullOrEmpty(model.CategoryCode) || model.CategoryCode == "AUTO-GENERATED")
                    {
                        var count = (await _unitOfWork.Categories.GetAllAsync()).Where(c => c.ParentCategoryId != null).Count() + 1;
                        model.CategoryCode = $"SC-{count:D3}";
                    }

                    model.CreatedAt = DateTime.UtcNow;
                    await _unitOfWork.Categories.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(SubCategoryList));
            }
            ViewBag.ParentCategories = await _unitOfWork.Categories.GetParentCategoriesAsync();
            return View("SubCategoryForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSubCategory(int id)
        {
            // Reuse the same logic as DeleteCategory since it deletes from the Categories table
            return await DeleteCategory(id);
        }
        #endregion

        #region Product
        [HttpGet]
        public async Task<IActionResult> ProductList()
        {
            var data = await _unitOfWork.Products.GetAllAsync();
            return View(data);
        }

        [HttpGet("{id?}")]
        public async Task<IActionResult> ProductForm(int? id)
        {
            await PopulateCompanyAndShopViewBag();
            ViewBag.Categories = await _unitOfWork.Categories.GetAllAsync();
            var uomList = await _unitOfWork.UnitOfMeasures.GetAllAsync();
            ViewBag.Uoms = uomList.Where(u => u.IsActive).Select(u => u.UomName).ToList();
            
            var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGen;

            var allProducts = await _unitOfWork.Products.GetAllAsync();
            ViewBag.AllProducts = allProducts.Where(p => p.IsActive && (p.ProductType == "Standard" || string.IsNullOrEmpty(p.ProductType)) && p.ProductId != (id ?? 0)).ToList();

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.Products.GetProductByProductId(id.Value);
                if (data == null) return NotFound();

                // Explicitly load variants for this product
                var variants = await _unitOfWork.ProductVariants.FindAsync(x=>x.ProductId == data.ProductId);
                data.ProductVariants = variants;

                // Explicitly load batches and their inventory for this product
                if (data.TrackBatches)
                {
                    var batches = await _unitOfWork.Batches.FindAsync(x => x.ProductId == data.ProductId);
                    foreach (var batch in batches)
                    {
                        batch.BatchInventories = await _unitOfWork.BatchInventories.FindAsync(bi => bi.BatchId == batch.BatchId);
                    }
                    data.ProductBatches = batches.ToList();
                }

                //// Explicitly load BOM components
                //data.BillOfMaterialParentProducts = await _unitOfWork.BillOfMaterials.AsQueryable()
                //    .Where(b => b.ParentProductId == data.ProductId)
                //    .Include(b => b.ComponentProduct)
                //    .ToListAsync();

                return View(data);
            }
            
            var model = new Product 
            { 
                IsActive = true, 
                CreatedAt = DateTime.UtcNow, 
                UpdatedAt = DateTime.UtcNow,
                Barcode = "8" + DateTime.UtcNow.ToString("yyMMddHHmmss")
            };
            if (autoGen == "true")
            {
                var count = (await _unitOfWork.Products.GetAllAsync()).Count() + 1;
                model.ProductCode = $"P-{count:D3}";
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpsertProduct(Product model, IFormFile? productImageFile)
        {
            if (string.IsNullOrEmpty(model.Sku))
            {
                model.Sku = model.ProductCode;
            }
            // if (ModelState.IsValid)
            {
                if (productImageFile != null)
                {
                    model.ImageUrl = await SaveResizedImage(productImageFile, @"uploads\products", model.ImageUrl);
                }
                ViewBag.Categories = await _unitOfWork.Categories.GetAllAsync();

                // Get UOM list from the new dedicated table
                var uomList = await _unitOfWork.UnitOfMeasures.GetAllAsync();
                ViewBag.Uoms = uomList.Where(u => u.IsActive).Select(u => u.UomCode).ToList();
                model.UpdatedAt = DateTime.UtcNow;
                if (model.ProductId > 0)
                {
                    // For updates, we need to handle the collection carefully.
                    // A simple approach is to remove existing and re-add, 
                    // or better yet, let EF track it if we load the original.
                    
                    var existingProduct = await _unitOfWork.Products.FindAsync(p => p.ProductId == model.ProductId);
                    var original = existingProduct.FirstOrDefault();
                    
                    if (original != null)
                    {
                        // Update main product properties
                        original.ProductName = model.ProductName;
                        original.ProductCode = model.ProductCode;
                        original.Sku = model.Sku;
                        original.Barcode = model.Barcode;
                        original.Description = model.Description;
                        original.CategoryId = model.CategoryId;
                        original.UnitOfMeasure = model.UnitOfMeasure;
                        original.CostPrice = model.CostPrice;
                        original.SellingPrice = model.SellingPrice;
                        original.MinMargin = model.MinMargin;
                        original.MaxDiscount = model.MaxDiscount;
                        original.ReorderLevel = model.ReorderLevel;
                        original.ReorderQuantity = model.ReorderQuantity;
                        original.TrackBatches = model.TrackBatches;
                        original.IsPerishable = model.IsPerishable;
                        original.ShelfLife = model.ShelfLife;
                        original.IsActive = model.IsActive;
                        original.Multiplier = model.Multiplier;
                        original.ProductType = model.ProductType;
                        original.UpdatedAt = DateTime.UtcNow;
                        if (!string.IsNullOrEmpty(model.ImageUrl)) original.ImageUrl = model.ImageUrl;

                        // Handle Variants: Remove existing and add new
                        var existingVariants = await _unitOfWork.ProductVariants.FindAsync(v => v.ProductId == model.ProductId);
                        if (existingVariants != null && existingVariants.Any())
                        {
                            _unitOfWork.ProductVariants.RemoveRange(existingVariants);
                        }

                        if (model.ProductVariants != null)
                        {
                            foreach (var variant in model.ProductVariants)
                            {
                                variant.ProductId = model.ProductId;
                                variant.CreatedAt = DateTime.UtcNow;
                                variant.IsActive = true;
                                await _unitOfWork.ProductVariants.AddAsync(variant);
                            }
                        }

                        // Handle BOM: Remove existing and add new
                        var existingBOM = await _unitOfWork.BillOfMaterials.FindAsync(b => b.ParentProductId == model.ProductId);
                        if (existingBOM != null && existingBOM.Any())
                        {
                            _unitOfWork.BillOfMaterials.RemoveRange(existingBOM);
                        }

                        if ((model.ProductType == "FinishedGood" || model.ProductType == "ProductionItem") && model.BillOfMaterialParentProducts != null)
                        {
                            foreach (var bom in model.BillOfMaterialParentProducts)
                            {
                                bom.ParentProductId = model.ProductId;
                                bom.CreatedAt = DateTime.UtcNow;
                                bom.UpdatedAt = DateTime.UtcNow;
                                await _unitOfWork.BillOfMaterials.AddAsync(bom);
                            }
                        }

                        _unitOfWork.Products.Update(original);
                    }
                }
                else
                {
                    // Check if auto-generation is enabled
                    var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
                    if (autoGen == "true" || string.IsNullOrEmpty(model.ProductCode) || model.ProductCode == "AUTO-GENERATED")
                    {
                        var count = (await _unitOfWork.Products.GetAllAsync()).Count() + 1;
                        model.ProductCode = $"P-{count:D3}";
                    }

                    if (string.IsNullOrEmpty(model.Barcode))
                    {
                        model.Barcode = "8" + DateTime.UtcNow.ToString("yyMMddHHmmss");
                    }
                    model.CreatedAt = DateTime.UtcNow;
                    model.UpdatedAt = DateTime.UtcNow;
                    
                    if (model.ProductVariants != null)
                    {
                        foreach (var variant in model.ProductVariants)
                        {
                            variant.CreatedAt = DateTime.UtcNow;
                            variant.IsActive = true;
                        }
                    }

                    if ((model.ProductType == "FinishedGood" || model.ProductType == "ProductionItem") && model.BillOfMaterialParentProducts != null)
                    {
                        foreach (var bom in model.BillOfMaterialParentProducts)
                        {
                            bom.CreatedAt = DateTime.UtcNow;
                            bom.UpdatedAt = DateTime.UtcNow;
                        }
                    }

                    await _unitOfWork.Products.AddAsync(model);
                    // EF will handle adding the ProductVariants automatically if they are in the model collection
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(ProductList));
            }


            return View("ProductForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> InitializeBatches(int productId)
        {
            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(productId);
                    if (product == null || !product.TrackBatches)
                        return Json(new { success = false, message = "Invalid product or batch tracking is not enabled." });

                    var existingBatches = await _unitOfWork.Batches.FindAsync(b => b.ProductId == productId);
                    if (existingBatches.Any())
                        return Json(new { success = false, message = "Batches already exist for this product." });

                    var inventories = await _unitOfWork.Inventories.FindAsync(i => i.ProductId == productId && i.TotalQuantity > 0);
                    if (!inventories.Any())
                        return Json(new { success = false, message = "No existing inventory found to initialize." });

                    await _unitOfWork.BeginTransactionAsync();

                    var batch = new ProductBatch
                    {
                        ProductId = productId,
                        BatchNumber = "LEGACY-" + DateTime.UtcNow.ToString("yyMMddHHmm"),
                        ManufacturingDate = DateTime.UtcNow,
                        ReceivingDate = DateTime.UtcNow,
                        TotalQuantityReceived = inventories.Sum(i => i.TotalQuantity),
                        CostPriceAtBatch = product.CostPrice,
                        Status = "Active",
                        Notes = "System-generated batch for legacy inventory.",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    await _unitOfWork.Batches.AddAsync(batch);
                    await _unitOfWork.SaveChangesAsync(); // get BatchId

                    foreach (var inv in inventories)
                    {
                        var batchInv = new BatchInventory
                        {
                            BatchId = batch.BatchId,
                            LocationId = inv.LocationId,
                            AvailableQuantity = inv.AvailableQuantity,
                            ReservedQuantity = inv.ReservedQuantity,
                            DamagedQuantity = inv.DamagedQuantity,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        await _unitOfWork.BatchInventories.AddAsync(batchInv);
                    }

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();

                    return Json(new { success = true, message = "Legacy inventory successfully migrated to a new batch." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var data = await _unitOfWork.Products.GetByIdAsync(id);
                if (data != null)
                {
                    _unitOfWork.Products.Remove(data);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true, message = "Deleted successfully" });
                }
                return Json(new { success = false, message = "Not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProductDetails(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) return Json(null);

            return Json(new
            {
                productId = product.ProductId,
                productName = product.ProductName,
                sellingPrice = product.SellingPrice,
                costPrice = product.CostPrice,
                multiplier = product.Multiplier
            });
        }
        #endregion

        #region UnitOfMeasureConversion
        [HttpGet]
        public async Task<IActionResult> UnitOfMeasureConversionList()
        {
            var data = await _unitOfWork.UnitOfMeasureConversions.GetAllAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> UnitOfMeasureConversionForm(int? id)
        {
            await PopulateCompanyAndShopViewBag();
            ViewBag.Products = await _unitOfWork.Products.GetAllAsync();
            
            // Get UOM list from the new dedicated table
            var uomList = await _unitOfWork.UnitOfMeasures.GetAllAsync();
            ViewBag.Uoms = uomList.Where(u => u.IsActive).Select(u => u.UomName).ToList();

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.UnitOfMeasureConversions.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            return View(new UnitOfMeasureConversion());
        }

        [HttpPost]
        public async Task<IActionResult> UpsertUnitOfMeasureConversion(UnitOfMeasureConversion model)
        {
          
                if (model.ConversionId > 0)
                {
                    _unitOfWork.UnitOfMeasureConversions.Update(model);
                }
                else
                {
                    await _unitOfWork.UnitOfMeasureConversions.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(UnitOfMeasureConversionList));
 
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUnitOfMeasureConversion(int id)
        {
            try
            {
                var data = await _unitOfWork.UnitOfMeasureConversions.GetByIdAsync(id);
                if (data != null)
                {
                    _unitOfWork.UnitOfMeasureConversions.Remove(data);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true, message = "Deleted successfully" });
                }
                return Json(new { success = false, message = "Not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region Employee
        [HttpGet]
        public async Task<IActionResult> EmployeeList()
        {
            var data = await _unitOfWork.Employees.GetAllAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> EmployeeForm(int? id)
        {
            await PopulateCompanyAndShopViewBag();
            var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGen;

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.Employees.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            
            var model = new Employee { IsActive = true };
            if (autoGen == "true")
            {
                var count = (await _unitOfWork.Employees.GetAllAsync()).Count() + 1;
                model.EmployeeCode = $"E-{count:D3}";
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpsertEmployee(Employee model)
        {
            if (ModelState.IsValid)
            {
                if (model.EmployeeId > 0)
                {
                    _unitOfWork.Employees.Update(model);
                }
                else
                {
                    // Check if auto-generation is enabled
                    var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
                    if (autoGen == "true" || string.IsNullOrEmpty(model.EmployeeCode) || model.EmployeeCode == "AUTO-GENERATED")
                    {
                        var count = (await _unitOfWork.Employees.GetAllAsync()).Count() + 1;
                        model.EmployeeCode = $"E-{count:D3}";
                    }

                    model.CreatedAt = DateTime.UtcNow;
                    await _unitOfWork.Employees.AddAsync(model);
                    await _unitOfWork.SaveChangesAsync(); // Get ID

                    // Auto-create Chart of Account for Employee
                    var coa = new ChartOfAccount
                    {
                        AccountCode = "EXP-E-" + model.EmployeeCode,
                        AccountName = $"Salary Expense - {model.FirstName} {model.LastName}",
                        AccountType = "Expenses",
                        ParentAccountNo = "Payroll",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.ChartOfAccounts.AddAsync(coa);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(EmployeeList));
            }
            return View("EmployeeForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var data = await _unitOfWork.Employees.GetByIdAsync(id);
                if (data != null)
                {
                    _unitOfWork.Employees.Remove(data);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true, message = "Deleted successfully" });
                }
                return Json(new { success = false, message = "Not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region Supplier
        [HttpGet]
        public async Task<IActionResult> SupplierList()
        {
            var data = await _unitOfWork.Suppliers.GetAllAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> SupplierForm(int? id)
        {
            await PopulateCompanyAndShopViewBag();
            var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGen;

            Supplier model;
            if (id.HasValue && id > 0)
            {
                model = await _unitOfWork.Suppliers.GetByIdAsync(id.Value);
                if (model == null) return NotFound();

                // Auto-migrate legacy suppliers: if AccountId is null, look for a matching account "AP-S-" + SupplierCode
                if (model.AccountId == null)
                {
                    var legacyCode = "AP-S-" + model.SupplierCode;
                    var existingCoa = (await _unitOfWork.ChartOfAccounts.FindAsync(a => a.AccountCode == legacyCode)).FirstOrDefault();
                    if (existingCoa != null)
                    {
                        model.AccountId = existingCoa.AccountId;
                        _unitOfWork.Suppliers.Update(model);
                        await _unitOfWork.SaveChangesAsync();
                    }
                }
            }
            else
            {
                model = new Supplier { IsActive = true };
                if (autoGen == "true")
                {
                    var count = (await _unitOfWork.Suppliers.GetAllAsync()).Count() + 1;
                    model.SupplierCode = $"S-{count:D3}";
                }
            }

            var activeAccounts = (await _unitOfWork.ChartOfAccounts.FindAsync(a => a.IsActive == true)).OrderBy(a => a.AccountName).ToList();
            ViewBag.Accounts = activeAccounts;
            ViewBag.AccountsList = activeAccounts.Select(a => new {
                AccountId = a.AccountId,
                DisplayName = $"{a.AccountCode} - {a.AccountName}"
            }).ToList();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpsertSupplier(Supplier model)
        {
            if (ModelState.IsValid)
            {
                if (model.AccountId == 0)
                {
                    model.AccountId = null;
                }

                if (model.SupplierId > 0)
                {
                    model.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.Suppliers.Update(model);
                }
                else
                {
                    // Check if auto-generation is enabled
                    var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
                    if (autoGen == "true" || string.IsNullOrEmpty(model.SupplierCode) || model.SupplierCode == "AUTO-GENERATED")
                    {
                        var count = (await _unitOfWork.Suppliers.GetAllAsync()).Count() + 1;
                        model.SupplierCode = $"S-{count:D3}";
                    }

                    model.CreatedAt = DateTime.UtcNow;
                    model.UpdatedAt = DateTime.UtcNow;

                    // If no account is selected, auto-create Chart of Account for Supplier
                    if (model.AccountId == null)
                    {
                        var coa = new ChartOfAccount
                        {
                            AccountCode = "AP-S-" + model.SupplierCode,
                            AccountName = $"Payable - {model.SupplierName}",
                            AccountType = "Liabilities",
                            ParentAccountNo = "Accounts Payable",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        };
                        await _unitOfWork.ChartOfAccounts.AddAsync(coa);
                        await _unitOfWork.SaveChangesAsync(); // Save to get the new AccountId
                        model.AccountId = coa.AccountId;
                    }

                    await _unitOfWork.Suppliers.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(SupplierList));
            }

            var activeAccounts = (await _unitOfWork.ChartOfAccounts.FindAsync(a => a.IsActive == true)).OrderBy(a => a.AccountName).ToList();
            ViewBag.Accounts = activeAccounts;
            ViewBag.AccountsList = activeAccounts.Select(a => new {
                AccountId = a.AccountId,
                DisplayName = $"{a.AccountCode} - {a.AccountName}"
            }).ToList();

            var autoGenSettings = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGenSettings;

            return View("SupplierForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            try
            {
                var data = await _unitOfWork.Suppliers.GetByIdAsync(id);
                if (data != null)
                {
                    _unitOfWork.Suppliers.Remove(data);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true, message = "Deleted successfully" });
                }
                return Json(new { success = false, message = "Not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region SystemSetting

        [HttpGet]
        public async Task<IActionResult> SystemSettingForm(int? id)
        {
            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.SystemSettings.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            return View(new SystemSetting());
        }

        [HttpPost]
        public async Task<IActionResult> UpsertSystemSetting(SystemSetting model)
        {
            if (ModelState.IsValid)
            {
                if (model.SettingId > 0)
                {
                    model.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.SystemSettings.Update(model);
                }
                else
                {
                    model.UpdatedAt = DateTime.UtcNow;
                    await _unitOfWork.SystemSettings.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(Settings));
            }
            return View("SystemSettingForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSystemSetting(int id)
        {
            try
            {
                var data = await _unitOfWork.SystemSettings.GetByIdAsync(id);
                if (data != null)
                {
                    _unitOfWork.SystemSettings.Remove(data);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true, message = "Deleted successfully" });
                }
                return Json(new { success = false, message = "Not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region UnitOfMeasure
        [HttpGet]
        public async Task<IActionResult> UnitOfMeasureList()
        {
            var data = await _unitOfWork.UnitOfMeasures.GetAllAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> UnitOfMeasureForm(int? id)
        {
            await PopulateCompanyAndShopViewBag();
            var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGen;

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.UnitOfMeasures.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            
            var model = new UnitOfMeasure { IsActive = true };
            if (autoGen == "true")
            {
                var count = (await _unitOfWork.UnitOfMeasures.GetAllAsync()).Count() + 1;
                model.UomCode = $"U-{count:D3}";
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpsertUnitOfMeasure(UnitOfMeasure model)
        {
            if (ModelState.IsValid)
            {
                if (model.UomId > 0)
                {
                    _unitOfWork.UnitOfMeasures.Update(model);
                }
                else
                {
                    // Check if auto-generation is enabled
                    var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
                    if (autoGen == "true" || string.IsNullOrEmpty(model.UomCode) || model.UomCode == "AUTO-GENERATED")
                    {
                        var count = (await _unitOfWork.UnitOfMeasures.GetAllAsync()).Count() + 1;
                        model.UomCode = $"U-{count:D3}";
                    }

                    await _unitOfWork.UnitOfMeasures.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(UnitOfMeasureList));
            }
            return View("UnitOfMeasureForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUnitOfMeasure(int id)
        {
            try
            {
                var data = await _unitOfWork.UnitOfMeasures.GetByIdAsync(id);
                if (data != null)
                {
                    _unitOfWork.UnitOfMeasures.Remove(data);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true, message = "Deleted successfully" });
                }
                return Json(new { success = false, message = "Not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region Location
        [HttpGet]
        public async Task<IActionResult> LocationList()
        {
            var data = await _unitOfWork.Locations.GetAllAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> LocationForm(int? id)
        {
            await PopulateCompanyAndShopViewBag();
            ViewBag.Managers = await _unitOfWork.Employees.FindAsync(e => e.Designation == "Manager" && e.IsActive == true);
            ViewBag.ParentLocations = await _unitOfWork.Locations.GetAllAsync();
            var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGen;

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.Locations.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            
            var model = new Location { IsActive = true };
            if (autoGen == "true")
            {
                var count = (await _unitOfWork.Locations.GetAllAsync()).Count() + 1;
                model.LocationCode = $"L-{count:D3}";
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpsertLocation(Location model)
        {
            if (ModelState.IsValid)
            {
                model.UpdatedAt = DateTime.UtcNow;
                if (model.LocationId > 0)
                {
                    _unitOfWork.Locations.Update(model);
                }
                else
                {
                    // Check if auto-generation is enabled
                    var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
                    if (autoGen == "true" || string.IsNullOrEmpty(model.LocationCode) || model.LocationCode == "AUTO-GENERATED")
                    {
                        var count = (await _unitOfWork.Locations.GetAllAsync()).Count() + 1;
                        model.LocationCode = $"L-{count:D3}";
                    }

                    model.CreatedAt = DateTime.UtcNow;
                    await _unitOfWork.Locations.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(LocationList));
            }
            ViewBag.Managers = await _unitOfWork.Employees.FindAsync(e => e.Designation == "Manager" && e.IsActive == true);
            ViewBag.ParentLocations = await _unitOfWork.Locations.GetAllAsync();
            return View("LocationForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLocation(int id)
        {
            try
            {
                var data = await _unitOfWork.Locations.GetByIdAsync(id);
                if (data != null)
                {
                    _unitOfWork.Locations.Remove(data);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true, message = "Location deleted successfully" });
                }
                return Json(new { success = false, message = "Location not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region SystemSettings
        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var settings = (await _unitOfWork.SystemSettings.GetAllAsync()).ToList();
            
            // Ensure IsAllowLoyalty exists
            if (!settings.Any(s => s.SettingKey == "IsAllowLoyalty"))
            {
                var newSetting = new SystemSetting 
                { 
                    SettingKey = "IsAllowLoyalty", 
                    SettingValue = "True", 
                    Description = "Enable or disable Loyalty features globally."
                };
                await _unitOfWork.SystemSettings.AddAsync(newSetting);
                await _unitOfWork.SaveChangesAsync();
                settings.Add(newSetting);
            }
            
            return View(settings);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSetting(string key, string value)
        {
            try
            {
                var settings = await _unitOfWork.SystemSettings.GetAllAsync();
                var setting = settings.FirstOrDefault(s => s.SettingKey == key);
                if (setting != null)
                {
                    setting.SettingValue = value;
                    setting.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.SystemSettings.Update(setting);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Setting not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResetDatabase()
        {
            try
            {
                var sql = @"
                    -- We will run this within a transaction for safety
                    BEGIN TRANSACTION;
                    BEGIN TRY
                        -- 1. Create a table variable to store the DROP and CREATE scripts
                        DECLARE @FKeyScripts TABLE (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            DropScript NVARCHAR(MAX),
                            CreateScript NVARCHAR(MAX)
                        );

                        -- Populate DROP and CREATE scripts dynamically
                        INSERT INTO @FKeyScripts (DropScript, CreateScript)
                        SELECT 
                            'ALTER TABLE ' + QUOTENAME(s.name) + '.' + QUOTENAME(t.name) + ' DROP CONSTRAINT ' + QUOTENAME(fk.name) + ';',
                            'ALTER TABLE ' + QUOTENAME(schema_name(t.schema_id)) + '.' + QUOTENAME(t.name) + 
                            ' ADD CONSTRAINT ' + QUOTENAME(fk.name) + 
                            ' FOREIGN KEY (' + 
                            STUFF((SELECT ', ' + QUOTENAME(c.name)
                                   FROM sys.foreign_key_columns fkc
                                   INNER JOIN sys.columns c ON fkc.parent_column_id = c.column_id AND fkc.parent_object_id = c.object_id
                                   WHERE fkc.constraint_object_id = fk.object_id
                                   ORDER BY fkc.constraint_column_id
                                   FOR XML PATH('')), 1, 2, '') + 
                            ') REFERENCES ' + QUOTENAME(schema_name(rt.schema_id)) + '.' + QUOTENAME(rt.name) + 
                            ' (' + 
                            STUFF((SELECT ', ' + QUOTENAME(c.name)
                                   FROM sys.foreign_key_columns fkc
                                   INNER JOIN sys.columns c ON fkc.referenced_column_id = c.column_id AND fkc.referenced_object_id = c.object_id
                                   WHERE fkc.constraint_object_id = fk.object_id
                                   ORDER BY fkc.constraint_column_id
                                   FOR XML PATH('')), 1, 2, '') + 
                            ')' + 
                            CASE 
                                WHEN fk.delete_referential_action = 1 THEN ' ON DELETE CASCADE'
                                WHEN fk.delete_referential_action = 2 THEN ' ON DELETE SET NULL'
                                WHEN fk.delete_referential_action = 3 THEN ' ON DELETE SET DEFAULT'
                                ELSE ''
                            END +
                            CASE 
                                WHEN fk.update_referential_action = 1 THEN ' ON UPDATE CASCADE'
                                WHEN fk.update_referential_action = 2 THEN ' ON UPDATE SET NULL'
                                WHEN fk.update_referential_action = 3 THEN ' ON UPDATE SET DEFAULT'
                                ELSE ''
                            END + ';'
                        FROM sys.foreign_keys AS fk
                        INNER JOIN sys.tables AS t ON fk.parent_object_id = t.object_id
                        INNER JOIN sys.schemas AS s ON t.schema_id = s.schema_id
                        INNER JOIN sys.tables AS rt ON fk.referenced_object_id = rt.object_id;

                        -- 2. Execute all DROP scripts
                        DECLARE @id INT, @dropSql NVARCHAR(MAX);
                        DECLARE drop_cursor CURSOR LOCAL FAST_FORWARD FOR 
                        SELECT Id, DropScript FROM @FKeyScripts;

                        OPEN drop_cursor;
                        FETCH NEXT FROM drop_cursor INTO @id, @dropSql;
                        WHILE @@FETCH_STATUS = 0
                        BEGIN
                            EXEC sp_executesql @dropSql;
                            FETCH NEXT FROM drop_cursor INTO @id, @dropSql;
                        END;
                        CLOSE drop_cursor;
                        DEALLOCATE drop_cursor;

                        -- 3. Clear transactional and unnecessary setup data tables
                        DELETE FROM AccountLedgers;
                        DELETE FROM Attendance;
                        DELETE FROM AuditLogs;
                        DELETE FROM BackgroundJobLogs;
                        DELETE FROM BatchAllocations;
                        DELETE FROM BatchExpiryAlerts;
                        DELETE FROM BatchInventory;
                        DELETE FROM BatchQualityControl;
                        DELETE FROM BatchTransferLogs;
                        DELETE FROM BillOfMaterials;
                        DELETE FROM Categories;
                        DELETE FROM CustomerAddresses;
                        DELETE FROM CustomerGroups;
                        DELETE FROM Customers;
                        DELETE FROM CycleCountDetails;
                        DELETE FROM CycleCounts;
                        DELETE FROM Employees;
                        DELETE FROM EmployeeShifts;
                        DELETE FROM GeneralLedger;
                        DELETE FROM GoodsReceiptNotes;
                        DELETE FROM GrnDetails;
                        DELETE FROM Inventory;
                        DELETE FROM Invoices;
                        DELETE FROM Locations;
                        DELETE FROM LoyaltyPoints;
                        DELETE FROM LoyaltyProgram;
                        DELETE FROM LoyaltyType;
                        DELETE FROM Payments;
                        DELETE FROM Payroll;
                        DELETE FROM POSTransactionDetails;
                        DELETE FROM POSTransactions;
                        DELETE FROM ProductBatches;
                        DELETE FROM ProductionEntries;
                        DELETE FROM Products;
                        DELETE FROM ProductVariants;
                        -- Re-added the Rest of the Tables
                        DELETE FROM Promotions;
                        DELETE FROM PurchaseInvoiceDetails;
                        DELETE FROM PurchaseInvoices;
                        DELETE FROM PurchaseOrderDetails;
                        DELETE FROM PurchaseOrders;
                        DELETE FROM QuotationDetails;
                        DELETE FROM Quotations;
                        DELETE FROM ReturnDetails;
                        DELETE FROM Returns;
                        DELETE FROM SaleDetails;
                        DELETE FROM Sales;
                        DELETE FROM StockAdjustmentDetails;
                        DELETE FROM StockAdjustments;
                        DELETE FROM StockMovements;
                        DELETE FROM StockTransferDetails;
                        DELETE FROM StockTransfers;
                        DELETE FROM Suppliers;
                        DELETE FROM VoucherLines;
                        DELETE FROM Vouchers;

                        -- 4. Reseed identities
                        DECLARE @tableName NVARCHAR(256);
                        DECLARE @reseedSql NVARCHAR(MAX);
                        DECLARE table_cursor CURSOR LOCAL FAST_FORWARD FOR 
                        SELECT t.name 
                        FROM sys.tables t
                        INNER JOIN sys.identity_columns c ON t.object_id = c.object_id
                        WHERE t.name IN (
                            'AccountLedgers', 'Attendance', 'AuditLogs', 'BackgroundJobLogs', 'BatchAllocations', 
                            'BatchExpiryAlerts', 'BatchInventory', 'BatchQualityControl', 'BatchTransferLogs', 
                            'BillOfMaterials', 'Categories', 'CustomerAddresses', 'CustomerGroups', 'Customers', 
                            'CycleCountDetails', 'CycleCounts', 'Employees', 'EmployeeShifts', 'GeneralLedger', 
                            'GoodsReceiptNotes', 'GrnDetails', 'Inventory', 'Invoices', 'Locations', 
                            'LoyaltyPoints', 'LoyaltyProgram', 'LoyaltyType', 'Payments', 'Payroll', 
                            'POSTransactionDetails', 'POSTransactions', 'ProductBatches', 'ProductionEntries', 
                            'Products', 'ProductVariants', 'Promotions', 'PurchaseInvoiceDetails', 'PurchaseInvoices', 
                            'PurchaseOrderDetails', 'PurchaseOrders', 'QuotationDetails', 'Quotations', 
                            'ReturnDetails', 'Returns', 'SaleDetails', 'Sales', 'StockAdjustmentDetails', 
                            'StockAdjustments', 'StockMovements', 'StockTransferDetails', 'StockTransfers', 
                            'Suppliers', 'VoucherLines', 'Vouchers'
                        );

                        OPEN table_cursor;
                        FETCH NEXT FROM table_cursor INTO @tableName;
                        WHILE @@FETCH_STATUS = 0
                        BEGIN
                            SET @reseedSql = 'DBCC CHECKIDENT (''' + @tableName + ''', RESEED, 0)';
                            EXEC sp_executesql @reseedSql;
                            FETCH NEXT FROM table_cursor INTO @tableName;
                        END;
                        CLOSE table_cursor;
                        DEALLOCATE table_cursor;

                        -- 5. Re-seed default customer groups (required for checkout flow)
                        INSERT INTO CustomerGroups (GroupName, Description, IsActive, CreatedAt, UpdatedAt) 
                        VALUES ('Walk-in', 'Walk-in customer group', 1, GETUTCDATE(), GETUTCDATE());
                        
                        INSERT INTO CustomerGroups (GroupName, Description, IsActive, CreatedAt, UpdatedAt) 
                        VALUES ('Foodpanda', 'Foodpanda customer group', 1, GETUTCDATE(), GETUTCDATE());
                        
                        INSERT INTO CustomerGroups (GroupName, Description, IsActive, CreatedAt, UpdatedAt) 
                        VALUES ('Online Delivery', 'Online Delivery customer group', 1, GETUTCDATE(), GETUTCDATE());

                        -- 6. Execute all CREATE scripts to restore foreign keys
                        DECLARE @createSql NVARCHAR(MAX);
                        DECLARE create_cursor CURSOR LOCAL FAST_FORWARD FOR 
                        SELECT Id, CreateScript FROM @FKeyScripts;

                        OPEN create_cursor;
                        FETCH NEXT FROM create_cursor INTO @id, @createSql;
                        WHILE @@FETCH_STATUS = 0
                        BEGIN
                            EXEC sp_executesql @createSql;
                            FETCH NEXT FROM create_cursor INTO @id, @createSql;
                        END;
                        CLOSE create_cursor;
                        DEALLOCATE create_cursor;

                        -- If all succeeded, commit transaction
                        COMMIT TRANSACTION;
                    END TRY
                    BEGIN CATCH
                        -- If any error occurs, rollback transaction to restore all foreign keys and data
                        IF @@TRANCOUNT > 0
                            ROLLBACK TRANSACTION;
                        
                        -- Throw the error so the caller knows it failed
                        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
                        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
                        DECLARE @ErrorState INT = ERROR_STATE();
                        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
                    END CATCH;
                ";

                await _dbContext.Database.ExecuteSqlRawAsync(sql);
                return Json(new { success = true, message = "System formatted successfully. All transaction data and master setups have been cleared. Core system settings, users, companies, and chart of accounts are preserved." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error formatting database: " + ex.Message });
            }
        }
        #endregion

        #region Helpers
        private async Task<string> SaveResizedImage(IFormFile file, string folder, string? oldImage, int width = 500, int height = 500)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string path = Path.Combine(wwwRootPath, folder);

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            if (!string.IsNullOrEmpty(oldImage))
            {
                var oldPath = Path.Combine(path, oldImage);
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
            }

            using (var image = await Image.LoadAsync(file.OpenReadStream()))
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(width, height),
                    Mode = ResizeMode.Crop
                }));
                await image.SaveAsync(Path.Combine(path, fileName));
            }

            return fileName;
        }

        [HttpPost]
        public async Task<IActionResult> UploadProductsExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select a valid Excel file.";
                return RedirectToAction(nameof(ProductList));
            }

            try
            {
                using (var stream = file.OpenReadStream())
                {
                    var rows = stream.Query(useHeaderRow: true).Cast<IDictionary<string, object>>().ToList();
                    
                    var categories = await _unitOfWork.Categories.GetAllAsync();
                    var categoryMap = new Dictionary<string, int>();
                    foreach (var c in categories)
                    {
                        var nameKey = c.CategoryName?.Trim().ToLower() ?? "";
                        if (!categoryMap.ContainsKey(nameKey))
                        {
                            categoryMap[nameKey] = c.CategoryId;
                        }
                    }
                    var parentCatCount = categories.Where(c => c.ParentCategoryId == null).Count();

                    var productsList = await _unitOfWork.Products.GetAllAsync();
                    var productMapByName = new Dictionary<string, Product>();
                    foreach (var p in productsList)
                    {
                        var nameKey = p.ProductName?.Trim().ToLower() ?? "";
                        if (!productMapByName.ContainsKey(nameKey))
                        {
                            productMapByName[nameKey] = p;
                        }
                    }
                    
                    var addedCount = 0;
                    var updatedCount = 0;
                    var errors = new List<string>();
                    var rowNum = 1;
                    var barcodeSeq = 0;

                    foreach (var row in rows)
                    {
                        rowNum++;
                        row.TryGetValue("ProductName", out var pNameObj);
                        row.TryGetValue("ProductCode", out var pCodeObj);
                        row.TryGetValue("Barcode", out var barcodeObj);
                        row.TryGetValue("ProductType", out var pTypeObj);
                        row.TryGetValue("CostPrice", out var costObj);
                        row.TryGetValue("SellingPrice", out var sellObj);
                        row.TryGetValue("CategoryName", out var catObj);
                        row.TryGetValue("UnitOfMeasure", out var uomObj);
                        row.TryGetValue("Description", out var descObj);
                        row.TryGetValue("MinMargin", out var minMarginObj);
                        row.TryGetValue("MaxDiscount", out var maxDiscountObj);
                        row.TryGetValue("ReorderLevel", out var reorderLevelObj);
                        row.TryGetValue("ReorderQuantity", out var reorderQuantityObj);
                        row.TryGetValue("TrackBatches", out var trackBatchesObj);
                        row.TryGetValue("IsPerishable", out var isPerishableObj);
                        row.TryGetValue("ShelfLife", out var shelfLifeObj);
                        row.TryGetValue("Multiplier", out var multiplierObj);
                        row.TryGetValue("BatchSize", out var batchSizeObj);

                        var productName = pNameObj?.ToString()?.Trim();
                        var productCode = pCodeObj?.ToString()?.Trim();
                        var barcode = barcodeObj?.ToString()?.Trim();
                        var productType = pTypeObj?.ToString()?.Trim() ?? "Standard";
                        var categoryName = catObj?.ToString()?.Trim();
                        var unitOfMeasure = uomObj?.ToString()?.Trim();
                        var description = descObj?.ToString()?.Trim();

                        if (string.IsNullOrEmpty(productName))
                        {
                            errors.Add($"Row {rowNum}: Product Name is required.");
                            continue;
                        }

                        decimal.TryParse(costObj?.ToString(), out var costPrice);
                        decimal.TryParse(sellObj?.ToString(), out var sellingPrice);

                        decimal? minMargin = null;
                        if (minMarginObj != null && !string.IsNullOrEmpty(minMarginObj.ToString()))
                        {
                            if (decimal.TryParse(minMarginObj.ToString(), out var d)) minMargin = d;
                        }

                        decimal? maxDiscount = null;
                        if (maxDiscountObj != null && !string.IsNullOrEmpty(maxDiscountObj.ToString()))
                        {
                            if (decimal.TryParse(maxDiscountObj.ToString(), out var d)) maxDiscount = d;
                        }

                        int reorderLevel = 10;
                        if (reorderLevelObj != null && !string.IsNullOrEmpty(reorderLevelObj.ToString()))
                        {
                            if (int.TryParse(reorderLevelObj.ToString(), out var i)) reorderLevel = i;
                        }

                        int? reorderQuantity = null;
                        if (reorderQuantityObj != null && !string.IsNullOrEmpty(reorderQuantityObj.ToString()))
                        {
                            if (int.TryParse(reorderQuantityObj.ToString(), out var i)) reorderQuantity = i;
                        }

                        bool trackBatches = false;
                        if (trackBatchesObj != null && !string.IsNullOrEmpty(trackBatchesObj.ToString()))
                        {
                            if (bool.TryParse(trackBatchesObj.ToString(), out var b)) trackBatches = b;
                        }

                        bool isPerishable = false;
                        if (isPerishableObj != null && !string.IsNullOrEmpty(isPerishableObj.ToString()))
                        {
                            if (bool.TryParse(isPerishableObj.ToString(), out var b)) isPerishable = b;
                        }

                        int? shelfLife = null;
                        if (shelfLifeObj != null && !string.IsNullOrEmpty(shelfLifeObj.ToString()))
                        {
                            if (int.TryParse(shelfLifeObj.ToString(), out var i)) shelfLife = i;
                        }

                        decimal multiplier = 1;
                        if (multiplierObj != null && !string.IsNullOrEmpty(multiplierObj.ToString()))
                        {
                            if (decimal.TryParse(multiplierObj.ToString(), out var d)) multiplier = d;
                        }

                        int? batchSize = null;
                        if (batchSizeObj != null && !string.IsNullOrEmpty(batchSizeObj.ToString()))
                        {
                            if (int.TryParse(batchSizeObj.ToString(), out var i)) batchSize = i;
                        }

                        int categoryId;
                        if (string.IsNullOrEmpty(categoryName))
                        {
                            var firstCat = categories.FirstOrDefault();
                            if (firstCat == null)
                            {
                                errors.Add($"Row {rowNum}: No categories exist in the database to map product '{productName}'.");
                                continue;
                            }
                            categoryId = firstCat.CategoryId;
                        }
                        else
                        {
                            var normalizedCat = categoryName.ToLower();
                            if (categoryMap.TryGetValue(normalizedCat, out var matchedId))
                            {
                                categoryId = matchedId;
                            }
                            else
                            {
                                parentCatCount++;
                                var categoryCode = $"C-{parentCatCount:D3}";
                                var newCat = new Category 
                                { 
                                    CategoryName = categoryName, 
                                    CategoryCode = categoryCode, 
                                    IsActive = true, 
                                    CreatedAt = DateTime.UtcNow 
                                };
                                await _unitOfWork.Categories.AddAsync(newCat);
                                await _unitOfWork.SaveChangesAsync();
                                categoryId = newCat.CategoryId;
                                categoryMap[normalizedCat] = categoryId;
                            }
                        }

                        var normalizedName = productName.ToLower();
                        if (productMapByName.TryGetValue(normalizedName, out var existingProduct))
                        {
                            existingProduct.ProductCode = string.IsNullOrEmpty(productCode) ? existingProduct.ProductCode : productCode;
                            existingProduct.Sku = existingProduct.ProductCode;
                            if (!string.IsNullOrEmpty(barcode))
                            {
                                existingProduct.Barcode = barcode;
                            }
                            existingProduct.ProductType = productType;
                            existingProduct.CostPrice = costPrice;
                            existingProduct.SellingPrice = sellingPrice;
                            existingProduct.CategoryId = categoryId;
                            existingProduct.UnitOfMeasure = string.IsNullOrEmpty(unitOfMeasure) ? "Piece" : unitOfMeasure;
                            existingProduct.Description = description;
                            existingProduct.MinMargin = minMargin;
                            existingProduct.MaxDiscount = maxDiscount;
                            existingProduct.ReorderLevel = reorderLevel;
                            existingProduct.ReorderQuantity = reorderQuantity;
                            existingProduct.TrackBatches = trackBatches;
                            existingProduct.IsPerishable = isPerishable;
                            existingProduct.ShelfLife = shelfLife;
                            existingProduct.Multiplier = multiplier;
                            existingProduct.BatchSize = batchSize;
                            existingProduct.UpdatedAt = DateTime.UtcNow;

                            _unitOfWork.Products.Update(existingProduct);
                            updatedCount++;
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(productCode))
                            {
                                var count = productsList.Count() + 1 + addedCount;
                                productCode = $"P-{count:D3}";
                            }

                            if (string.IsNullOrEmpty(barcode))
                            {
                                barcodeSeq++;
                                barcode = "8" + DateTime.UtcNow.ToString("yyMMddHH") + barcodeSeq.ToString("D4");
                            }

                            var product = new Product
                            {
                                ProductName = productName,
                                ProductCode = productCode,
                                Sku = productCode,
                                Barcode = barcode,
                                ProductType = productType,
                                CostPrice = costPrice,
                                SellingPrice = sellingPrice,
                                CategoryId = categoryId,
                                UnitOfMeasure = string.IsNullOrEmpty(unitOfMeasure) ? "Piece" : unitOfMeasure,
                                Description = description,
                                MinMargin = minMargin,
                                MaxDiscount = maxDiscount,
                                ReorderLevel = reorderLevel,
                                ReorderQuantity = reorderQuantity,
                                TrackBatches = trackBatches,
                                IsPerishable = isPerishable,
                                ShelfLife = shelfLife,
                                Multiplier = multiplier,
                                BatchSize = batchSize,
                                IsActive = true,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            };

                            await _unitOfWork.Products.AddAsync(product);
                            addedCount++;
                            productMapByName[normalizedName] = product;
                        }
                    }

                    if (addedCount > 0 || updatedCount > 0)
                    {
                        await _unitOfWork.SaveChangesAsync();
                    }

                    if (errors.Any())
                    {
                        TempData["ErrorMessage"] = $"Imported {addedCount} new products. Updated {updatedCount} products. Errors: " + string.Join(" | ", errors);
                    }
                    else
                    {
                        TempData["SuccessMessage"] = $"Successfully imported {addedCount} new products and updated {updatedCount} existing products.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to import products: " + ex.Message;
            }

            return RedirectToAction(nameof(ProductList));
        }

        [HttpGet]
        public async Task<IActionResult> BOMSetup(int? productId)
        {
            var allProductsList = await _unitOfWork.Products.GetAllAsync();
            var bomProducts = allProductsList.Where(p => p.IsActive && (p.ProductType == "FinishedGood" || p.ProductType == "ProductionItem")).ToList();
            ViewBag.BOMProducts = bomProducts;

            Product product = null;
            if (productId.HasValue && productId.Value > 0)
            {
                product = bomProducts.FirstOrDefault(p => p.ProductId == productId.Value);
            }
            else
            {
                product = bomProducts.FirstOrDefault();
            }

            if (product == null)
            {
                TempData["ErrorMessage"] = "No Finished Goods or Production Items found to configure BOM.";
                return RedirectToAction(nameof(ProductList));
            }

            // Reload the product with complete mapping details
            product = await _unitOfWork.Products.GetProductByProductId(product.ProductId);

            product.BillOfMaterialParentProducts = await _unitOfWork.BillOfMaterials.AsQueryable()
                .Where(b => b.ParentProductId == product.ProductId)
                .Include(b => b.ComponentProduct)
                .ToListAsync();

            ViewBag.AllProducts = allProductsList.Where(p => p.IsActive && (p.ProductType == "Standard" || string.IsNullOrEmpty(p.ProductType)) && p.ProductId != product.ProductId).ToList();
            ViewBag.Conversions = await _unitOfWork.UnitOfMeasureConversions.GetAllAsync();

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> SaveBOM(int productId, List<BillOfMaterial> components)
        {
            try
            {
                var product = await _unitOfWork.Products.GetByIdAsync(productId);
                if (product == null) return NotFound();

                var existingBOM = await _unitOfWork.BillOfMaterials.FindAsync(b => b.ParentProductId == productId);
                if (existingBOM != null && existingBOM.Any())
                {
                    _unitOfWork.BillOfMaterials.RemoveRange(existingBOM);
                }

                if (components != null)
                {
                    foreach (var bom in components)
                    {
                        if (bom.ComponentProductId > 0 && bom.Quantity > 0)
                        {
                            bom.ParentProductId = productId;
                            bom.CreatedAt = DateTime.UtcNow;
                            bom.UpdatedAt = DateTime.UtcNow;
                            await _unitOfWork.BillOfMaterials.AddAsync(bom);
                        }
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                TempData["SuccessMessage"] = "BOM Recipe saved successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to save BOM: " + ex.Message;
            }

            return RedirectToAction(nameof(BOMSetup), new { productId = productId });
        }

        [HttpGet]
        public async Task<IActionResult> BOMList()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var bomRequiredProducts = products
                .Where(p => p.IsActive && (p.ProductType == "FinishedGood" || p.ProductType == "ProductionItem"))
                .ToList();

            var boms = await _unitOfWork.BillOfMaterials.AsQueryable()
                .Include(b => b.ComponentProduct)
                .ToListAsync();

            var bomGroups = boms.GroupBy(b => b.ParentProductId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var viewModel = bomRequiredProducts.Select(p => {
                var componentList = bomGroups.TryGetValue(p.ProductId, out var compList) ? compList : new List<BillOfMaterial>();
                return new BOMListViewModel
                {
                    ParentProductId = p.ProductId,
                    ParentProductName = p.ProductName,
                    ParentProductCode = p.ProductCode,
                    ParentProductType = p.ProductType,
                    ComponentCount = componentList.Count,
                    TotalCost = componentList.Sum(c => c.Quantity * (c.ComponentProduct?.CostPrice ?? 0))
                };
            }).ToList();

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBOM(int productId)
        {
            try
            {
                var existingBOM = await _unitOfWork.BillOfMaterials.FindAsync(b => b.ParentProductId == productId);
                if (existingBOM != null && existingBOM.Any())
                {
                    _unitOfWork.BillOfMaterials.RemoveRange(existingBOM);
                    await _unitOfWork.SaveChangesAsync();
                    TempData["SuccessMessage"] = "BOM Recipe cleared successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "No BOM Recipe found to clear.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to clear BOM: " + ex.Message;
            }
            return RedirectToAction(nameof(BOMList));
        }

        [HttpGet]
        public IActionResult DownloadProductTemplate()
        {
            var memoryStream = new MemoryStream();
            var columns = new[]
            {
                new 
                {
                    ProductName = "Sample Product",
                    ProductCode = "P-101",
                    Barcode = "8260526083512",
                    ProductType = "Standard", // Standard, FinishedGood, ProductionItem
                    CostPrice = 10.00,
                    SellingPrice = 15.00,
                    CategoryName = "Sample Category",
                    UnitOfMeasure = "Piece",
                    Description = "Sample description",
                    MinMargin = 5.00,
                    MaxDiscount = 10.00,
                    ReorderLevel = 10,
                    ReorderQuantity = 100,
                    TrackBatches = "False", // True/False
                    IsPerishable = "False", // True/False
                    ShelfLife = 0, // Days
                    Multiplier = 1.00,
                    BatchSize = 1
                }
            };

            MiniExcel.SaveAs(memoryStream, columns);
            memoryStream.Position = 0;
            return File(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ProductImportTemplate.xlsx");
        }
        #endregion

        #region Company Setup
        // GET: Definition/CompanySetup (Setup screen)
        [HttpGet]
        public async Task<IActionResult> CompanySetup()
        {
            // Fetch first company or create one if none exists (just in case)
            var companies = await _unitOfWork.Companies.GetAllAsync();
            var company = companies.FirstOrDefault();
            if (company == null)
            {
                company = new Company
                {
                    CompanyName = "Default Company",
                    CompanyCode = "COMP01",
                    Address = "Company Head Office Address",
                    PhoneNumber = "+1-234-567-890",
                    Email = "info@defaultcompany.com",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Companies.AddAsync(company);
                await _unitOfWork.SaveChangesAsync();
            }

            var shops = await _unitOfWork.Shops.FindAsync(s => s.CompanyId == company.CompanyId);
            
            ViewBag.Company = company;
            ViewBag.Shops = shops.OrderBy(s => s.ShopName).ToList();

            return View(company);
        }

        // POST: Definition/EditCompany
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCompany(Company model, IFormFile? logoFile)
        {
            if (ModelState.IsValid)
            {
                var company = await _unitOfWork.Companies.GetByIdAsync(model.CompanyId);
                if (company != null)
                {
                    if (logoFile != null)
                    {
                        string? oldFileName = null;
                        if (!string.IsNullOrEmpty(company.LogoUrl) && company.LogoUrl.StartsWith("/uploads/logos/"))
                        {
                            oldFileName = company.LogoUrl.Substring("/uploads/logos/".Length);
                        }

                        var newFileName = await SaveResizedImage(logoFile, @"uploads\logos", oldFileName);
                        model.LogoUrl = "/uploads/logos/" + newFileName;
                    }
                    else
                    {
                        model.LogoUrl = company.LogoUrl;
                    }

                    company.CompanyName = model.CompanyName;
                    company.CompanyCode = model.CompanyCode;
                    company.Address = model.Address;
                    company.PhoneNumber = model.PhoneNumber;
                    company.Email = model.Email;
                    company.TaxNumber = model.TaxNumber;
                    company.LogoUrl = model.LogoUrl;
                    company.UpdatedAt = DateTime.UtcNow;

                    _unitOfWork.Companies.Update(company);
                    await _unitOfWork.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = "Company details updated successfully!";
                    return RedirectToAction(nameof(CompanySetup));
                }
            }
            
            TempData["ErrorMessage"] = "Failed to update company details.";
            return RedirectToAction(nameof(CompanySetup));
        }

        // POST: Definition/SaveShop
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveShop(Shop model)
        {
            if (string.IsNullOrWhiteSpace(model.ShopName) || string.IsNullOrWhiteSpace(model.ShopCode))
            {
                TempData["ErrorMessage"] = "Shop Name and Shop Code are required.";
                return RedirectToAction(nameof(CompanySetup));
            }

            if (model.ShopId == 0)
            {
                // Create
                model.CreatedAt = DateTime.UtcNow;
                model.IsActive = true;
                await _unitOfWork.Shops.AddAsync(model);
                TempData["SuccessMessage"] = "Shop created successfully!";
            }
            else
            {
                // Edit
                var shop = await _unitOfWork.Shops.GetByIdAsync(model.ShopId);
                if (shop != null)
                {
                    shop.ShopName = model.ShopName;
                    shop.ShopCode = model.ShopCode;
                    shop.Address = model.Address;
                    shop.PhoneNumber = model.PhoneNumber;
                    shop.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.Shops.Update(shop);
                    TempData["SuccessMessage"] = "Shop updated successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Shop not found.";
                    return RedirectToAction(nameof(CompanySetup));
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return RedirectToAction(nameof(CompanySetup));
        }

        // POST: Definition/ToggleShop
        [HttpPost]
        public async Task<IActionResult> ToggleShop(int id, bool isActive)
        {
            var shop = await _unitOfWork.Shops.GetByIdAsync(id);
            if (shop != null)
            {
                shop.IsActive = isActive;
                shop.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Shops.Update(shop);
                await _unitOfWork.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Shop not found." });
        }

        // GET: Definition/GetShopDetails
        [HttpGet]
        public async Task<IActionResult> GetShopDetails(int id)
        {
            var shop = await _unitOfWork.Shops.GetByIdAsync(id);
            if (shop != null)
            {
                return Json(new
                {
                    success = true,
                    shop = new
                    {
                        shop.ShopId,
                        shop.ShopName,
                        shop.ShopCode,
                        shop.CompanyId,
                        shop.Address,
                        shop.PhoneNumber,
                        shop.IsActive
                    }
                });
            }
            return Json(new { success = false, message = "Shop not found." });
        }
        #endregion

        #region Pricing Template
        [HttpGet]
        public async Task<IActionResult> PricingTemplate()
        {
            var products = (await _unitOfWork.Products.GetAllAsync())
                .Where(p => p.IsActive)
                .OrderBy(p => p.ProductName)
                .ToList();

            var variants = (await _unitOfWork.ProductVariants.FindAsync(v => v.IsActive))
                .ToList();

            var templates = (await _unitOfWork.PricingTemplates.GetAllAsync())
                .ToList();

            var viewModel = new List<PricingTemplateViewModel>();

            foreach (var p in products)
            {
                var prodVariants = variants.Where(v => v.ProductId == p.ProductId).ToList();
                var hasVariants = prodVariants.Any();

                var prodTemplate = templates.FirstOrDefault(t => t.ProductId == p.ProductId && t.VariantId == null);

                var vm = new PricingTemplateViewModel
                {
                    ProductId = p.ProductId,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    Sku = p.Sku,
                    DefaultCostPrice = p.CostPrice,
                    DefaultSellingPrice = p.SellingPrice,
                    TemplateCostPrice = prodTemplate != null ? prodTemplate.CostPrice : p.CostPrice,
                    TemplateSellingPrice = prodTemplate != null ? prodTemplate.SellingPrice : p.SellingPrice,
                    HasVariants = hasVariants
                };

                if (hasVariants)
                {
                    foreach (var v in prodVariants)
                    {
                        var varTemplate = templates.FirstOrDefault(t => t.ProductId == p.ProductId && t.VariantId == v.VariantId);
                        vm.Variants.Add(new PricingTemplateVariantViewModel
                        {
                            VariantId = v.VariantId,
                            VariantSku = v.VariantSku,
                            VariantName = v.VariantName,
                            DefaultCostPrice = v.VariantCostPrice ?? 0,
                            DefaultSellingPrice = v.VariantSellingPrice ?? 0,
                            TemplateCostPrice = varTemplate != null ? varTemplate.CostPrice : (v.VariantCostPrice ?? 0),
                            TemplateSellingPrice = varTemplate != null ? varTemplate.SellingPrice : (v.VariantSellingPrice ?? 0)
                        });
                    }
                }

                viewModel.Add(vm);
            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePricing([FromBody] List<PricingTemplateUpdateModel> updates)
        {
            if (updates == null || !updates.Any())
                return Json(new { success = false, message = "No updates received." });

            try
            {
                var existingTemplates = (await _unitOfWork.PricingTemplates.GetAllAsync()).ToList();

                foreach (var update in updates)
                {
                    var existing = existingTemplates.FirstOrDefault(t => 
                        t.ProductId == update.ProductId && 
                        t.VariantId == update.VariantId);

                    if (existing != null)
                    {
                        existing.CostPrice = update.CostPrice;
                        existing.SellingPrice = update.SellingPrice;
                        existing.UpdatedAt = DateTime.UtcNow;
                        _unitOfWork.PricingTemplates.Update(existing);
                    }
                    else
                    {
                        var newTemplate = new PricingTemplate
                        {
                            ProductId = update.ProductId,
                            VariantId = update.VariantId,
                            CostPrice = update.CostPrice,
                            SellingPrice = update.SellingPrice,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        await _unitOfWork.PricingTemplates.AddAsync(newTemplate);
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                return Json(new { success = true, message = "Pricing updated successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion
    }

    public class PricingTemplateViewModel
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string Sku { get; set; } = null!;
        public decimal DefaultCostPrice { get; set; }
        public decimal DefaultSellingPrice { get; set; }
        public decimal TemplateCostPrice { get; set; }
        public decimal TemplateSellingPrice { get; set; }
        public bool HasVariants { get; set; }
        public List<PricingTemplateVariantViewModel> Variants { get; set; } = new();
    }

    public class PricingTemplateVariantViewModel
    {
        public int VariantId { get; set; }
        public string VariantSku { get; set; } = null!;
        public string? VariantName { get; set; }
        public decimal DefaultCostPrice { get; set; }
        public decimal DefaultSellingPrice { get; set; }
        public decimal TemplateCostPrice { get; set; }
        public decimal TemplateSellingPrice { get; set; }
    }

    public class PricingTemplateUpdateModel
    {
        public int ProductId { get; set; }
        public int? VariantId { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
    }
}
