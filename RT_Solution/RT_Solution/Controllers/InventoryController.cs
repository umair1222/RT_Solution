using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace RT_Solution.Controllers
{
    public class InventoryController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryController(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #region Sales
        [HttpGet]
        public async Task<IActionResult> SalesList()
        {
            var data = (await _unitOfWork.Sales.GetAllAsync()).Where(s => s.Status != "Inactive").ToList();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> SalesForm(int? id)
        {
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.Customers = await _unitOfWork.Customers.AsQueryable().Include(c => c.CustomerGroup).ToListAsync();
            ViewBag.CustomerGroups = await _unitOfWork.CustomerGroups.GetAllAsync();
            ViewBag.Cashiers = await _unitOfWork.Users.GetAllAsync();
            var allProductsList = (await _unitOfWork.Products.GetAllAsync()).ToList();
            var pricingTemplates = (await _unitOfWork.PricingTemplates.GetAllAsync()).ToList();
            foreach (var p in allProductsList)
            {
                var template = pricingTemplates.FirstOrDefault(t => t.ProductId == p.ProductId && t.VariantId == null);
                if (template != null)
                {
                    p.CostPrice = template.CostPrice;
                    p.SellingPrice = template.SellingPrice;
                }
            }

            ViewBag.Products = allProductsList
                .Where(p => p.IsActive && p.ProductType != "Standard" && !string.IsNullOrEmpty(p.ProductType))
                .OrderBy(p => p.ProductName)
                .ToList(); // Needed for line items — only FinishedGood / ProductionItem

            var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGen;

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.Sales.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            
            var model = new Sale { SaleDate = DateTime.UtcNow };
            if (autoGen == "true")
            {
                var count = (await _unitOfWork.Sales.GetAllAsync()).Count() + 1;
                model.SaleNumber = $"SO-{DateTime.UtcNow:yyyyMMdd}-{count:D3}";
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpsertSale([FromBody] Sale model)
        {
            if (model == null || !model.SaleDetails.Any())
                return Json(new { success = false, message = "Invalid data or no line items provided." });

            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();
                    // --- SERVER-SIDE POS RECALCULATION (Security Measure) ---
                    decimal subTotal = 0;
                    foreach (var detail in model.SaleDetails)
                    {
                        var product = await _unitOfWork.Products.GetByIdAsync(detail.ProductId);
                        if (product != null)
                        {
                            // Enforce DB Selling Price
                            // NOTE: product.Multiplier is a BOM/recipe conversion factor (grams per unit, etc.)
                            // and must NOT be applied to the sale price. BaseTotal = Qty x UnitPrice only.
                            var template = (await _unitOfWork.PricingTemplates.FindAsync(pt => pt.ProductId == detail.ProductId && pt.VariantId == null)).FirstOrDefault();
                            detail.UnitPrice = template != null ? template.SellingPrice : product.SellingPrice;
                            
                            decimal baseTotal = detail.Quantity * detail.UnitPrice;
                            
                            // Prevent negative discounts/taxes from frontend
                            detail.DiscountPercentage = Math.Max(0, detail.DiscountPercentage??0);
                            detail.TaxPercentage = Math.Max(0, detail.TaxPercentage??0);

                            detail.DiscountAmount = (baseTotal * detail.DiscountPercentage) / 100;
                            detail.TaxAmount = (baseTotal * detail.TaxPercentage) / 100;
                            
                            detail.LineTotal = baseTotal - detail.DiscountAmount??0 + detail.TaxAmount??0;
                            subTotal += detail.LineTotal;
                        }
                    }

                    model.TotalAmount = subTotal;

                    // Loyalty logic placeholder: if model had LoyaltyDiscount we'd subtract it here
                    // Assuming for now Loyalty is mapped into the overall DiscountPercentage/Amount by the frontend
                    // We recalculate global tax and discount
                 //   model.DiscountPercentage = Math.Max(0, model.DiscountPercentage ?? 0);
                //    model.TaxPercentage = Math.Max(0, model.TaxPercentage);

                    //   model.DiscountAmount = (subTotal * model.DiscountPercentage) / 100;
                    //    model.TaxAmount = (subTotal * model.TaxPercentage) / 100;

                    model.TotalAmount = subTotal - model.DiscountAmount + model.TaxAmount??0;
                    if (model.TotalAmount < 0) model.TotalAmount = 0;
                    // --- END RECALCULATION ---

                    if (model.SaleId > 0)
                    {
                        model.CreatedAt = DateTime.UtcNow;
                        _unitOfWork.Sales.Update(model);
                    }
                    else
                    {
                        var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
                        if (autoGen == "true" || string.IsNullOrEmpty(model.SaleNumber) || model.SaleNumber == "AUTO-GENERATED")
                        {
                            var today = DateTime.UtcNow;
                            var datePart = today.ToString("yyyyMMdd");
                            var count = (await _unitOfWork.SaleDetails.GetAllAsync()).Count() + 1;
                            model.SaleNumber = $"SO-{datePart}-{count:D3}";
                        }

                        model.CreatedAt = DateTime.UtcNow;
                     //   model.UpdatedAt = DateTime.UtcNow;
                        await _unitOfWork.Sales.AddAsync(model);
                        await _unitOfWork.SaveChangesAsync(); // Generate SaleId and SaleDetailIds

                        //// --- LOYALTY LOGIC START ---
                        if (model.CustomerId.HasValue)
                        {
                            decimal pointsRedeemed = 0;
                            if (!string.IsNullOrEmpty(model.Notes) && model.Notes.StartsWith("Points Redeemed: "))
                            {
                                decimal.TryParse(model.Notes.Replace("Points Redeemed: ", ""), out pointsRedeemed);
                            }

                            //    // 1. Log Redeemed Points
                            if (pointsRedeemed > 0)
                            {
                                await _unitOfWork.LoyaltyPoints.AddAsync(new LoyaltyPoint
                                {
                                    CustomerId = model.CustomerId.Value,
                                    OrderId = model.SaleId,
                                    PointsRedeemed = pointsRedeemed,
                                    PointsEarned = 0,
                                    TransactionType = "Redemption",
                                    ReferenceNumber = model.SaleNumber,
                                    Notes = $"Redeemed on Sale {model.SaleNumber}",
                                    CreatedAt = DateTime.UtcNow
                                });
                            }
                        }
                        await _unitOfWork.SaveChangesAsync();

                        //    // 2. Log Earned Points based on active Program
                        //    var activeProgram = (await _unitOfWork.LoyaltyPrograms.GetAllAsync())
                        //        .Where(p => p.IsActive && (!p.StartDate.HasValue || p.StartDate <= DateTime.UtcNow) && (!p.EndDate.HasValue || p.EndDate >= DateTime.UtcNow))
                        //        .OrderByDescending(p => p.PointsPerRupee)
                        //        .FirstOrDefault();

                        //    if (activeProgram != null && activeProgram.PointsPerRupee.HasValue && activeProgram.PointsPerRupee.Value > 0)
                        //    {
                        //        decimal rewardValue = activeProgram.RewardValue ?? 1;
                        //        decimal pointsEarned = Math.Floor((model.TotalAmount / activeProgram.PointsPerRupee.Value) * rewardValue);
                        //        if (pointsEarned > 0)
                        //        {
                        //            await _unitOfWork.LoyaltyPoints.AddAsync(new LoyaltyPoint
                        //            {
                        //                CustomerId = model.CustomerId.Value,
                        //                OrderId = model.SaleId,
                        //                PointsEarned = pointsEarned,
                        //                PointsRedeemed = 0,
                        //                TransactionType = "Earned",
                        //                ReferenceNumber = model.SaleNumber,
                        //                Notes = $"Earned from Sale {model.SaleNumber} ({activeProgram.ProgramName})",
                        //                CreatedAt = DateTime.UtcNow
                        //            });
                        //        }
                        //    }
                        //   
                        //}
                        //// --- LOYALTY LOGIC END ---

                        var allInventories = await _unitOfWork.Inventories.GetAllAsync();
                        foreach (var item in model.SaleDetails)
                        {
                            var inventory = allInventories.FirstOrDefault(i => i.ProductId == item.ProductId && i.LocationId == model.LocationId);
                            
                            if (inventory != null)
                            {
                                inventory.AvailableQuantity -= item.Quantity;
                                inventory.TotalQuantity -= item.Quantity;
                                inventory.UpdatedAt = DateTime.UtcNow;
                                _unitOfWork.Inventories.Update(inventory);
                            }
                            else
                            {
                                var newInv = new Inventory 
                                {
                                    ProductId = item.ProductId,
                                    LocationId = model.LocationId,
                                    AvailableQuantity = -item.Quantity,
                                    TotalQuantity = -item.Quantity,
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                };
                                await _unitOfWork.Inventories.AddAsync(newInv);
                            }

                            var movement = new StockMovement
                            {
                                ProductId = item.ProductId,
                                LocationId = model.LocationId,
                                MovementType = "OUT",
                                Quantity = item.Quantity,
                                ReferenceNumber = model.SaleNumber,
                                Notes = "Sales Order Checkout",
                                CreatedBy = model.CreatedBy,
                                CreatedAt = DateTime.UtcNow
                            };
                            await _unitOfWork.StockMovements.AddAsync(movement);

                            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                            
                            // --- AUTO-BATCH DEDUCTION (FEFO) ---
                            if (product != null && product.TrackBatches)
                            {
                                var remainingToAllocate = item.Quantity;
                                var activeBatches = (await _unitOfWork.Batches.GetActiveBatchesAsync(item.ProductId))
                                    .OrderBy(b => b.ExpiryDate).ToList();

                                foreach (var batch in activeBatches)
                                {
                                    if (remainingToAllocate <= 0) break;

                                    var batchInv = (await _unitOfWork.BatchInventories.FindAsync(bi => bi.BatchId == batch.BatchId && bi.LocationId == model.LocationId))
                                        .FirstOrDefault();

                                    if (batchInv != null && batchInv.AvailableQuantity > 0)
                                    {
                                        var deductQty = Math.Min(remainingToAllocate, batchInv.AvailableQuantity);
                                        
                                        batchInv.AvailableQuantity -= deductQty;
                                        batchInv.UpdatedAt = DateTime.UtcNow;
                                        _unitOfWork.BatchInventories.Update(batchInv);

                                        // Create Allocation
                                        await _unitOfWork.BatchAllocations.AddAsync(new BatchAllocation
                                        {
                                            SaleDetailId = item.DetailId, // This might be 0 if not saved yet, we need to save Sale first!
                                            BatchId = batch.BatchId,
                                            AllocatedQuantity = deductQty,
                                            FulfilledQuantity = deductQty,
                                            Status = "Completed",
                                            CreatedAt = DateTime.UtcNow
                                        });

                                        remainingToAllocate -= deductQty;
                                    }
                                }

                                if (remainingToAllocate > 0)
                                {
                                    throw new Exception($"Insufficient stock in batches for product {product.ProductName}. Missing: {remainingToAllocate}");
                                }
                            }
                            // --- END BATCH LOGIC ---
                        }
                    }

                    // --- AUTO-POST VOUCHER (JV) for Sale ---
                    var customer = model.CustomerId.HasValue ? await _unitOfWork.Customers.GetByIdAsync(model.CustomerId.Value) : null;
                    var salesAcc = await GetAccountCodeFromSetupAsync("Sales", "INC-SAL-001");
                    var receivableAcc = await GetAccountCodeFromSetupAsync("Receivable", "CU-001");
                    
                    var vLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                    {
                        (receivableAcc, model.TotalAmount, 0), // Debit Customer
                        (salesAcc, 0, model.TotalAmount) // Credit Sales
                    };

                    await AutoPostVoucherAsync("JV", model.SaleNumber, $"Sales Order Checkout: {model.SaleNumber}", vLines, model.CreatedBy);

                    // --- COGS ENTRY: Dr COGS / Cr Inventory (based on product cost prices) ---
                    await PostCOGSForSaleAsync(model.SaleDetails, model.SaleNumber, model.CreatedBy);

                    await _unitOfWork.CommitTransactionAsync();
                    return Json(new { success = true, url = Url.Action("SalesList") });

                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSale(int id)
        {
            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();
                    
                    var data = await _unitOfWork.Sales.GetByIdAsync(id);
                    if (data != null)
                    {
                        data.Status = "Inactive";
                        _unitOfWork.Sales.Update(data);
                        
                        var details = await _unitOfWork.SaleDetails.GetDetailsBySaleIdAsync(id);
                        var allInventories = await _unitOfWork.Inventories.GetAllAsync();

                        foreach (var item in details)
                        {
                            var inventory = allInventories.FirstOrDefault(i => i.ProductId == item.ProductId && i.LocationId == data.LocationId);
                            if (inventory != null)
                            {
                                inventory.AvailableQuantity += item.Quantity;
                                inventory.TotalQuantity += item.Quantity;
                                inventory.UpdatedAt = DateTime.UtcNow;
                                _unitOfWork.Inventories.Update(inventory);
                            }

                            var movement = new StockMovement
                            {
                                ProductId = item.ProductId,
                                LocationId = data.LocationId,
                                MovementType = "IN",
                                Quantity = item.Quantity,
                                ReferenceNumber = data.SaleNumber + "-DEL",
                                Notes = "Sale Deleted (Reversal)",
                                CreatedBy = data.CreatedBy,
                                CreatedAt = DateTime.UtcNow
                            };
                            await _unitOfWork.StockMovements.AddAsync(movement);

                            // --- BATCH REVERSAL ---
                            var allocations = (await _unitOfWork.BatchAllocations.FindAsync(ba => ba.SaleDetailId == item.DetailId)).ToList();
                            foreach (var alloc in allocations)
                            {
                                var batchInv = (await _unitOfWork.BatchInventories.FindAsync(bi => bi.BatchId == alloc.BatchId && bi.LocationId == data.LocationId)).FirstOrDefault();
                                if (batchInv != null)
                                {
                                    batchInv.AvailableQuantity += alloc.AllocatedQuantity;
                                    batchInv.UpdatedAt = DateTime.UtcNow;
                                    _unitOfWork.BatchInventories.Update(batchInv);
                                }
                                alloc.Status = "Returned";
                                _unitOfWork.BatchAllocations.Update(alloc);
                            }
                        }

                        var log = new AuditLog
                        {
                            UserId = data.CreatedBy > 0 ? data.CreatedBy : 1,
                            Action = "Soft Delete Sale",
                            TableName = "Sales",
                            RecordId = data.SaleId,
                            NewValue = "Sale marked as Inactive and stock reversed.",
                            CreatedAt = DateTime.UtcNow
                        };
                        await _unitOfWork.AuditLogs.AddAsync(log);

                        // --- ACCOUNTING REVERSAL: Un-wind the original revenue JV and COGS JV ---
                        var salesAcc = await GetAccountCodeFromSetupAsync("Sales", "INC-SAL-001");
                        var receivableAcc = await GetAccountCodeFromSetupAsync("Receivable", "CU-001");
                        var cogsAcc = await GetAccountCodeFromSetupAsync("COGS", "EXP-COG-001");
                        var inventoryAcc = await GetAccountCodeFromSetupAsync("Inventory", "AST-INV-001");

                        // Reverse revenue entry: Dr Sales / Cr Receivable
                        var reverseRevenueLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                        {
                            (salesAcc,       data.TotalAmount, 0),   // Dr Sales (reverse credit)
                            (receivableAcc,  0, data.TotalAmount)    // Cr Receivable (reverse debit)
                        };
                        await AutoPostVoucherAsync("JV", data.SaleNumber + "-REV",
                            $"Sale Reversal (Deleted): {data.SaleNumber}", reverseRevenueLines, data.CreatedBy > 0 ? data.CreatedBy : 1);

                        // Reverse COGS entry: Dr Inventory / Cr COGS (re-book the cost back into inventory)
                        var saleDetails = await _unitOfWork.SaleDetails.GetDetailsBySaleIdAsync(id);
                        decimal totalCost = 0;
                        foreach (var si in saleDetails)
                        {
                            var prod = await _unitOfWork.Products.GetByIdAsync(si.ProductId);
                            if (prod != null && prod.CostPrice > 0)
                                totalCost += si.Quantity * prod.CostPrice;
                        }
                        if (totalCost > 0)
                        {
                            var reverseCOGSLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                            {
                                (inventoryAcc, totalCost, 0),  // Dr Inventory (reverse credit)
                                (cogsAcc,      0, totalCost)   // Cr COGS (reverse debit)
                            };
                            await AutoPostVoucherAsync("JV", data.SaleNumber + "-COGS-REV",
                                $"COGS Reversal (Deleted): {data.SaleNumber}", reverseCOGSLines, data.CreatedBy > 0 ? data.CreatedBy : 1);
                        }

                        await _unitOfWork.CommitTransactionAsync();
                        return Json(new { success = true, message = "Sale deleted (marked inactive) and stock reversed successfully" });

                    }
                    return Json(new { success = false, message = "Not found or already inactive" });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }
        #endregion

        #region Inventory
        [HttpGet]
        public async Task<IActionResult> InventoryList()
        {
            var data = await _unitOfWork.Inventories.GetAllWithDetailsAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> InventoryForm(int? id)
        {
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.Products = await _unitOfWork.Products.GetAllAsync();

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.Inventories.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            return View(new Inventory());
        }

        [HttpPost]
        public async Task<IActionResult> UpsertInventory(Inventory model)
        {
            if (ModelState.IsValid)
            {
                return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
                {
                    try
                    {
                        await _unitOfWork.BeginTransactionAsync();

                        decimal diff = 0;
                        string action = "";

                        if (model.InventoryId > 0)
                        {
                            var existing = await _unitOfWork.Inventories.GetByIdAsync(model.InventoryId);
                            if (existing != null)
                            {
                                diff = model.AvailableQuantity - existing.AvailableQuantity;
                                
                                existing.ProductId = model.ProductId;
                                existing.LocationId = model.LocationId;
                                existing.AvailableQuantity = model.AvailableQuantity;
                                existing.TotalQuantity = model.TotalQuantity;
                                existing.ReservedQuantity = model.ReservedQuantity;
                                existing.DamagedQuantity = model.DamagedQuantity;
                                existing.BinLocation = model.BinLocation;
                                existing.UpdatedAt = DateTime.UtcNow;
                                _unitOfWork.Inventories.Update(existing);
                                action = "Update Inventory";
                            }
                        }
                        else
                        {
                            model.CreatedAt = DateTime.UtcNow;
                            model.UpdatedAt = DateTime.UtcNow;
                            await _unitOfWork.Inventories.AddAsync(model);
                            diff = model.AvailableQuantity;
                            action = "Create Inventory";
                        }

                        var log = new AuditLog
                        {
                            UserId = 1,
                            Action = action,
                            TableName = "Inventory",
                            NewValue = $"Quantity manually adjusted. Diff: {diff}. Total: {model.AvailableQuantity}",
                            CreatedAt = DateTime.UtcNow
                        };
                        await _unitOfWork.AuditLogs.AddAsync(log);

                        if (diff != 0)
                        {
                            var movement = new StockMovement
                            {
                                ProductId = model.ProductId,
                                LocationId = model.LocationId,
                                MovementType = diff > 0 ? "IN" : "OUT",
                                Quantity = Math.Abs(diff),
                                ReferenceNumber = "MANUAL-ADJ",
                                Notes = "Manual Inventory Adjustment",
                                CreatedBy = 1,
                                CreatedAt = DateTime.UtcNow
                            };
                            await _unitOfWork.StockMovements.AddAsync(movement);
                        }

                        await _unitOfWork.CommitTransactionAsync();
                        return RedirectToAction(nameof(InventoryList));
                    }
                    catch (Exception ex)
                    {
                        await _unitOfWork.RollbackTransactionAsync();
                        ModelState.AddModelError("", "Error saving inventory: " + ex.Message);
                        return View("InventoryForm", model);
                    }
                });
            }
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.Products = await _unitOfWork.Products.GetAllAsync();
            return View("InventoryForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();
                    var data = await _unitOfWork.Inventories.GetByIdAsync(id);
                    if (data != null)
                    {
                        _unitOfWork.Inventories.Remove(data);
                        
                        var log = new AuditLog
                        {
                            UserId = 1,
                            Action = "Hard Delete Inventory",
                            TableName = "Inventory",
                            RecordId = data.InventoryId,
                            NewValue = $"Deleted inventory record for Product {data.ProductId} at Location {data.LocationId}",
                            CreatedAt = DateTime.UtcNow
                        };
                        await _unitOfWork.AuditLogs.AddAsync(log);

                        await _unitOfWork.CommitTransactionAsync();
                        return Json(new { success = true, message = "Deleted successfully with Audit Log" });
                    }
                    return Json(new { success = false, message = "Not found" });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }
        #endregion

        #region Stock Adjustments
        [HttpGet]
        public async Task<IActionResult> AdjustmentList()
        {
            var adjustments = (await _unitOfWork.StockAdjustments.GetAllAsync())
                .OrderByDescending(a => a.AdjustmentDate).ToList();
            
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.Products = await _unitOfWork.Products.GetAllAsync();
            
            return View(adjustments);
        }

        [HttpGet]
        public async Task<IActionResult> AdjustmentForm(int? id)
        {
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.Products = await _unitOfWork.Products.GetAllAsync();
            
            if (id.HasValue && id > 0)
            {
                var adjustment = (await _unitOfWork.StockAdjustments.FindAsync(a => a.AdjustmentId == id.Value))
                    .FirstOrDefault();
                
                if (adjustment == null) return NotFound();

                ViewBag.Details = (await _unitOfWork.StockAdjustmentDetails.FindAsync(d => d.AdjustmentId == id.Value)).ToList();
                return View(adjustment);
            }

            var newAdjustment = new StockAdjustment 
            { 
                AdjustmentDate = DateTime.UtcNow,
                AdjustmentNumber = "ADJ-" + DateTime.UtcNow.Ticks.ToString().Substring(10)
            };
            return View(newAdjustment);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessAdjustment([FromBody] StockAdjustment model)
        {
            if (model == null || !model.StockAdjustmentDetails.Any())
                return Json(new { success = false, message = "Invalid data or no items provided." });

            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                    if (model.AdjustmentId > 0)
                    {
                        return Json(new { success = false, message = "Completed adjustments cannot be edited." });
                    }
                    else
                    {
                        model.CreatedAt = DateTime.UtcNow;
                        model.CreatedBy = currentUserId;
                        model.Status = "Completed";
                        
                        await _unitOfWork.StockAdjustments.AddAsync(model);
                        await _unitOfWork.SaveChangesAsync(); 

                        foreach (var detail in model.StockAdjustmentDetails)
                        {
                            detail.AdjustmentId = model.AdjustmentId;
                            
                            var inventory = (await _unitOfWork.Inventories.FindAsync(i => i.ProductId == detail.ProductId && i.LocationId == model.LocationId))
                                .FirstOrDefault();

                            decimal prevQty = inventory?.AvailableQuantity ?? 0;
                            detail.PreviousQuantity = prevQty;
                            detail.NewQuantity = prevQty + detail.AdjustedQuantity;

                            if (inventory != null)
                            {
                                inventory.AvailableQuantity += detail.AdjustedQuantity;
                                inventory.TotalQuantity += detail.AdjustedQuantity;
                                inventory.UpdatedAt = DateTime.UtcNow;
                                _unitOfWork.Inventories.Update(inventory);
                            }
                            else
                            {
                                await _unitOfWork.Inventories.AddAsync(new Inventory
                                {
                                    ProductId = detail.ProductId,
                                    LocationId = model.LocationId,
                                    AvailableQuantity = detail.AdjustedQuantity,
                                    TotalQuantity = detail.AdjustedQuantity,
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                });
                            }

                            if (detail.BatchId.HasValue)
                            {
                                var batchInv = (await _unitOfWork.BatchInventories.FindAsync(bi => bi.BatchId == detail.BatchId && bi.LocationId == model.LocationId))
                                    .FirstOrDefault();
                                
                                if (batchInv != null)
                                {
                                    batchInv.AvailableQuantity += detail.AdjustedQuantity;
                                    batchInv.UpdatedAt = DateTime.UtcNow;
                                    _unitOfWork.BatchInventories.Update(batchInv);
                                }
                                else
                                {
                                    await _unitOfWork.BatchInventories.AddAsync(new BatchInventory
                                    {
                                        BatchId = detail.BatchId.Value,
                                        LocationId = model.LocationId,
                                        AvailableQuantity = detail.AdjustedQuantity,
                                        CreatedAt = DateTime.UtcNow,
                                        UpdatedAt = DateTime.UtcNow
                                    });
                                }
                            }

                            await _unitOfWork.StockMovements.AddAsync(new StockMovement
                            {
                                ProductId = detail.ProductId,
                                LocationId = model.LocationId,
                                Quantity = Math.Abs(detail.AdjustedQuantity),
                                MovementType = detail.AdjustedQuantity > 0 ? "IN" : "OUT",
                                ReferenceNumber = model.AdjustmentNumber,
                                Notes = $"Manual Adjustment: {model.Reason}",
                                CreatedBy = currentUserId,
                                CreatedAt = DateTime.UtcNow
                            });

                            await _unitOfWork.StockAdjustmentDetails.AddAsync(detail);
                        }

                        await _unitOfWork.AuditLogs.AddAsync(new AuditLog
                        {
                            UserId = currentUserId,
                            Action = "Stock Adjustment",
                            TableName = "StockAdjustments",
                            NewValue = $"Manual adjustment #{model.AdjustmentNumber} completed.",
                            CreatedAt = DateTime.UtcNow
                        });

                        // --- GL ENTRY FOR STOCK ADJUSTMENT ---
                        // Calculate net adjustment value (qty × cost price)
                        decimal adjNetValue = 0;
                        foreach (var det in model.StockAdjustmentDetails)
                        {
                            var adjProd = await _unitOfWork.Products.GetByIdAsync(det.ProductId);
                            if (adjProd != null && adjProd.CostPrice > 0)
                                adjNetValue += det.AdjustedQuantity * adjProd.CostPrice;
                        }
                        if (adjNetValue != 0)
                        {
                            var invAcc   = await GetAccountCodeFromSetupAsync("Inventory", "AST-INV-001");
                            var cogsAcc  = await GetAccountCodeFromSetupAsync("COGS", "EXP-COG-001");
                            List<(string AccCode, decimal Debit, decimal Credit)> adjLines;
                            if (adjNetValue > 0)
                            {
                                // Positive adjustment: Dr Inventory / Cr Adjustment (treated as reversal of cost)
                                adjLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                                {
                                    (invAcc,  adjNetValue, 0),
                                    (cogsAcc, 0, adjNetValue)
                                };
                            }
                            else
                            {
                                // Negative adjustment (write-off): Dr COGS (loss) / Cr Inventory
                                decimal absVal = Math.Abs(adjNetValue);
                                adjLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                                {
                                    (cogsAcc, absVal, 0),
                                    (invAcc,  0, absVal)
                                };
                            }
                            await AutoPostVoucherAsync("JV", model.AdjustmentNumber,
                                $"Stock Adjustment: {model.AdjustmentNumber} — {model.Reason}", adjLines, currentUserId);
                        }
                    }

                    await _unitOfWork.CommitTransactionAsync();
                    return Json(new { success = true, message = "Adjustment saved and inventory updated." });

                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetStockBalance(int productId, int locationId, int? batchId)
        {
            if (batchId.HasValue && batchId > 0)
            {
                var batchInv = (await _unitOfWork.BatchInventories.FindAsync(bi => bi.BatchId == batchId && bi.LocationId == locationId)).FirstOrDefault();
                return Json(new { balance = batchInv?.AvailableQuantity ?? 0 });
            }
            else
            {
                var inv = (await _unitOfWork.Inventories.FindAsync(i => i.ProductId == productId && i.LocationId == locationId)).FirstOrDefault();
                return Json(new { balance = inv?.AvailableQuantity ?? 0 });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProductBatches(int productId)
        {
            var batches = await _unitOfWork.Batches.GetActiveBatchesAsync(productId);
            return Json(batches.Select(b => new { b.BatchId, b.BatchNumber, b.ExpiryDate }));
        }
        #endregion

        #region Sale Returns
        [HttpGet]
        public async Task<IActionResult> ReturnList()
        {
            var data = await _unitOfWork.Returns.GetAllAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> ReturnForm(int? id)
        {
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.Customers = await _unitOfWork.Customers.GetAllAsync();

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.Returns.GetReturnWithDetailsAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }

            var model = new Return 
            { 
                ReturnDate = DateTime.UtcNow,
                ReturnNumber = "SR-" + DateTime.UtcNow.Ticks.ToString().Substring(10),
                ReturnStatus = "Completed"
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetSaleDetails(string saleNumber)
        {
            var sale = (await _unitOfWork.Sales.FindAsync(s => s.SaleNumber == saleNumber)).FirstOrDefault();
            if (sale == null) return Json(new { success = false, message = "Sale not found." });

            // --- RETURN POLICY CHECK ---
            var policySetting = await _unitOfWork.SystemSettings.GetSettingValueAsync("ReturnPolicyDays");
            int policyDays = int.TryParse(policySetting, out int days) ? days : 7;
            
            var diff = DateTime.UtcNow - sale.SaleDate;
            if (diff.TotalDays > policyDays)
            {
                return Json(new { 
                    success = false, 
                    message = $"Return policy expired. This sale was made on {sale.SaleDate:yyyy-MM-dd}, which is more than {policyDays} days ago." 
                });
            }
            // --- END CHECK ---

            var details = await _unitOfWork.SaleDetails.GetDetailsBySaleIdAsync(sale.SaleId);
            
            var result = details.Select(d => new {
                d.ProductId,
                ProductName = d.Product?.ProductName,
                d.Quantity,
                d.UnitPrice,
                Allocations = _unitOfWork.BatchAllocations.FindAsync(ba => ba.SaleDetailId == d.DetailId).Result
                    .Select(ba => new { ba.BatchId, BatchNumber = ba.Batch?.BatchNumber, ba.AllocatedQuantity })
            });

            return Json(new { success = true, saleId = sale.SaleId, customerId = sale.CustomerId, locationId = sale.LocationId, items = result });
        }

        [HttpPost]
        public async Task<IActionResult> ProcessReturn([FromBody] Return model)
        {
            if (model == null || !model.ReturnDetails.Any())
                return Json(new { success = false, message = "Invalid data or no items provided." });

            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");
                    model.ProcessedBy = currentUserId;
                    model.CreatedAt = DateTime.UtcNow;

                    await _unitOfWork.Returns.AddAsync(model);
                    await _unitOfWork.SaveChangesAsync(); // Get ID

                    foreach (var detail in model.ReturnDetails)
                    {
                        detail.ReturnId = model.ReturnId;
                        
                        // 1. Update Inventory
                        var inventory = (await _unitOfWork.Inventories.FindAsync(i => i.ProductId == detail.ProductId && i.LocationId == model.LocationId))
                            .FirstOrDefault();

                        if (inventory != null)
                        {
                            inventory.AvailableQuantity += detail.Quantity;
                            inventory.TotalQuantity += detail.Quantity;
                            inventory.UpdatedAt = DateTime.UtcNow;
                            _unitOfWork.Inventories.Update(inventory);
                        }
                        else
                        {
                            await _unitOfWork.Inventories.AddAsync(new Inventory
                            {
                                ProductId = detail.ProductId,
                                LocationId = model.LocationId,
                                AvailableQuantity = detail.Quantity,
                                TotalQuantity = detail.Quantity,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            });
                        }

                        // 2. Update Batch Inventory if applicable
                        if (detail.BatchId.HasValue)
                        {
                            var batchInv = (await _unitOfWork.BatchInventories.FindAsync(bi => bi.BatchId == detail.BatchId && bi.LocationId == model.LocationId))
                                .FirstOrDefault();
                            
                            if (batchInv != null)
                            {
                                batchInv.AvailableQuantity += detail.Quantity;
                                batchInv.UpdatedAt = DateTime.UtcNow;
                                _unitOfWork.BatchInventories.Update(batchInv);
                            }
                            else
                            {
                                await _unitOfWork.BatchInventories.AddAsync(new BatchInventory
                                {
                                    BatchId = detail.BatchId.Value,
                                    LocationId = model.LocationId,
                                    AvailableQuantity = detail.Quantity,
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                });
                            }
                        }

                        // 3. Log Stock Movement
                        await _unitOfWork.StockMovements.AddAsync(new StockMovement
                        {
                            ProductId = detail.ProductId,
                            LocationId = model.LocationId,
                            Quantity = detail.Quantity,
                            MovementType = "IN",
                            ReferenceNumber = model.ReturnNumber,
                            Notes = $"Sale Return: {model.ReturnReason}",
                            CreatedBy = currentUserId,
                            CreatedAt = DateTime.UtcNow
                        });

                        await _unitOfWork.ReturnDetails.AddAsync(detail);
                    }

                    await _unitOfWork.AuditLogs.AddAsync(new AuditLog
                    {
                        UserId = currentUserId,
                        Action = "Sale Return",
                        TableName = "Returns",
                        NewValue = $"Return #{model.ReturnNumber} processed for Sale #{model.SaleId}.",
                        CreatedAt = DateTime.UtcNow
                    });

                    // --- AUTO-POST VOUCHER (JV) for Return ---
                    var returnTotal = model.RefundAmount ?? model.ReturnDetails.Sum(d => d.Quantity * d.RefundPrice);
                    var customer = model.CustomerId.HasValue ? await _unitOfWork.Customers.GetByIdAsync(model.CustomerId.Value) : null;
                    var retAcc = await GetAccountCodeFromSetupAsync("SalesReturn", "EXP-SR-001");
                    var receivableAcc = await GetAccountCodeFromSetupAsync("Receivable", "CU-001");
                    
                    var vLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                    {
                        (retAcc, returnTotal, 0), // Debit Sales Return
                        (receivableAcc, 0, returnTotal) // Credit Customer
                    };

                    await AutoPostVoucherAsync("JV", model.ReturnNumber, $"Sales Return: {model.ReturnNumber}", vLines, currentUserId);

                    // --- COGS RETURN ENTRY: Dr Inventory / Cr COGS ---
                    await PostCOGSForReturnAsync(model.ReturnDetails, model.ReturnNumber, currentUserId);

                    await _unitOfWork.CommitTransactionAsync();
                    return Json(new { success = true, message = "Return processed, stock updated, and voucher posted." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }
        #endregion

        #region Product Batches & Expiry Management
        [HttpGet]
        public async Task<IActionResult> Batches()
        {
            var batches = await _unitOfWork.ProductBatches.GetAllAsync();
            var products = await _unitOfWork.Products.GetAllAsync();
            ViewBag.Products = products.ToDictionary(p => p.ProductId, p => p);

            var batchInventories = await _unitOfWork.BatchInventories.GetAllAsync();
            ViewBag.BatchInventories = batchInventories.ToList();

            var locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.Locations = locations.ToDictionary(l => l.LocationId, l => l.LocationName);

            return View(batches.OrderByDescending(b => b.ExpiryDate).ToList());
        }

        [HttpPost]
        public async Task<IActionResult> RecalculateBatches()
        {
            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    var products = (await _unitOfWork.Products.GetAllAsync()).Where(p => p.TrackBatches).ToList();
                    var inventories = (await _unitOfWork.Inventories.GetAllAsync()).Where(i => i.AvailableQuantity > 0).ToList();
                    var batches = (await _unitOfWork.ProductBatches.GetAllAsync()).ToList();
                    var batchInvs = (await _unitOfWork.BatchInventories.GetAllAsync()).ToList();

                    int newBatchesCreated = 0;
                    int expiredCount = 0;

                    // 1. Update status of existing batches if they are expired
                    foreach (var batch in batches)
                    {
                        if (batch.ExpiryDate.HasValue && batch.ExpiryDate.Value < DateTime.UtcNow)
                        {
                            if (batch.Status != "Expired")
                            {
                                batch.Status = "Expired";
                                batch.UpdatedAt = DateTime.UtcNow;
                                _unitOfWork.ProductBatches.Update(batch);
                                expiredCount++;
                            }
                        }
                    }

                    // 2. Check for missing batches
                    foreach (var inv in inventories)
                    {
                        var product = products.FirstOrDefault(p => p.ProductId == inv.ProductId);
                        if (product == null) continue;

                        var productBatches = batches.Where(b => b.ProductId == inv.ProductId).Select(b => b.BatchId).ToList();
                        var locationBatchInvs = batchInvs.Where(bi => bi.LocationId == inv.LocationId && productBatches.Contains(bi.BatchId)).ToList();
                        var sumBatchQty = locationBatchInvs.Sum(bi => bi.AvailableQuantity);

                        var diff = inv.AvailableQuantity - sumBatchQty;
                        if (diff > 0)
                        {
                            DateTime? expiryDate = null;
                            if (product.ShelfLife.HasValue && product.ShelfLife.Value > 0)
                            {
                                expiryDate = DateTime.UtcNow.AddDays(product.ShelfLife.Value);
                            }
                            else
                            {
                                expiryDate = DateTime.UtcNow.AddMonths(1);
                            }

                            int batchSize = product.BatchSize ?? 0;
                            if (batchSize > 0)
                            {
                                decimal remaining = diff;
                                int idx = 1;
                                while (remaining > 0)
                                {
                                    decimal currentQty = Math.Min(remaining, (decimal)batchSize);
                                    remaining -= currentQty;

                                    var newBatch = new ProductBatch
                                    {
                                        ProductId = product.ProductId,
                                        BatchNumber = $"RECALC-{inv.LocationId}-{DateTime.UtcNow:yyMMddHHmm}-{idx}",
                                        ReceivingDate = DateTime.UtcNow,
                                        ManufacturingDate = DateTime.UtcNow,
                                        ExpiryDate = expiryDate,
                                        TotalQuantityReceived = currentQty,
                                        CostPriceAtBatch = product.CostPrice,
                                        Status = (expiryDate.HasValue && expiryDate.Value < DateTime.UtcNow) ? "Expired" : "Active",
                                        CreatedAt = DateTime.UtcNow,
                                        UpdatedAt = DateTime.UtcNow,
                                        Notes = "Auto-created during batch reconciliation."
                                    };
                                    await _unitOfWork.ProductBatches.AddAsync(newBatch);
                                    await _unitOfWork.SaveChangesAsync();

                                    await _unitOfWork.BatchInventories.AddAsync(new BatchInventory
                                    {
                                        BatchId = newBatch.BatchId,
                                        LocationId = inv.LocationId,
                                        AvailableQuantity = currentQty,
                                        DamagedQuantity = 0,
                                        CreatedAt = DateTime.UtcNow,
                                        UpdatedAt = DateTime.UtcNow
                                    });

                                    newBatchesCreated++;
                                    idx++;
                                }
                            }
                            else
                            {
                                var newBatch = new ProductBatch
                                {
                                    ProductId = product.ProductId,
                                    BatchNumber = $"RECALC-{inv.LocationId}-{DateTime.UtcNow:yyMMddHHmm}",
                                    ReceivingDate = DateTime.UtcNow,
                                    ManufacturingDate = DateTime.UtcNow,
                                    ExpiryDate = expiryDate,
                                    TotalQuantityReceived = diff,
                                    CostPriceAtBatch = product.CostPrice,
                                    Status = (expiryDate.HasValue && expiryDate.Value < DateTime.UtcNow) ? "Expired" : "Active",
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow,
                                    Notes = "Auto-created during batch reconciliation."
                                };
                                await _unitOfWork.ProductBatches.AddAsync(newBatch);
                                await _unitOfWork.SaveChangesAsync();

                                await _unitOfWork.BatchInventories.AddAsync(new BatchInventory
                                {
                                    BatchId = newBatch.BatchId,
                                    LocationId = inv.LocationId,
                                    AvailableQuantity = diff,
                                    DamagedQuantity = 0,
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                });

                                newBatchesCreated++;
                            }
                        }
                    }

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();

                    return Json(new { 
                        success = true, 
                        message = $"Reconciliation complete! {newBatchesCreated} new batches created and {expiredCount} batches marked as expired." 
                    });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }
        #endregion

        #region Product Opening Setup
        [HttpGet]
        public async Task<IActionResult> ProductOpening()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var locations = await _unitOfWork.Locations.GetAllAsync();
            
            ViewBag.Products = products.ToList();
            ViewBag.Locations = locations.ToList();
            
            var movements = (await _unitOfWork.StockMovements.GetAllAsync())
                .Where(m => m.ReferenceNumber == "OPENING-STOCK")
                .OrderByDescending(m => m.CreatedAt)
                .ToList();

            ViewBag.ProductDict = products.ToDictionary(p => p.ProductId, p => p.ProductName);
            ViewBag.LocationDict = locations.ToDictionary(l => l.LocationId, l => l.LocationName);

            return View(movements);
        }

        [HttpPost]
        public async Task<IActionResult> SaveProductOpening([FromBody] ProductOpeningModel model)
        {
            if (model == null || model.ProductId <= 0 || model.LocationId <= 0 || model.Quantity <= 0)
            {
                return Json(new { success = false, message = "Invalid opening stock data." });
            }

            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    var product = await _unitOfWork.Products.GetByIdAsync(model.ProductId);
                    if (product == null)
                    {
                        return Json(new { success = false, message = "Product not found." });
                    }

                    var location = await _unitOfWork.Locations.GetByIdAsync(model.LocationId);
                    if (location == null)
                    {
                        return Json(new { success = false, message = "Location not found." });
                    }

                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                    // 1. Update/Create Inventory
                    var inventory = (await _unitOfWork.Inventories.GetAllAsync())
                        .FirstOrDefault(i => i.ProductId == model.ProductId && i.LocationId == model.LocationId);

                    if (inventory != null)
                    {
                        inventory.AvailableQuantity += model.Quantity;
                        inventory.TotalQuantity += model.Quantity;
                        inventory.UpdatedAt = DateTime.UtcNow;
                        _unitOfWork.Inventories.Update(inventory);
                    }
                    else
                    {
                        inventory = new Inventory
                        {
                            ProductId = model.ProductId,
                            LocationId = model.LocationId,
                            AvailableQuantity = model.Quantity,
                            DamagedQuantity = 0,
                            TotalQuantity = model.Quantity,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        await _unitOfWork.Inventories.AddAsync(inventory);
                    }
                    await _unitOfWork.SaveChangesAsync();

                    // 2. Create Batch(es) if tracked
                    if (product.TrackBatches)
                    {
                        DateTime? expiryDate = model.ExpiryDate;
                        if (!expiryDate.HasValue)
                        {
                            expiryDate = product.ShelfLife.HasValue 
                                ? DateTime.UtcNow.AddDays(product.ShelfLife.Value) 
                                : DateTime.UtcNow.AddMonths(1);
                        }

                        int batchSize = product.BatchSize ?? 0;
                        string baseBatchNo = $"OP-{model.LocationId}-{model.ProductId}-{DateTime.UtcNow:yyMMddHHmm}";

                        if (batchSize > 0)
                        {
                            decimal remaining = model.Quantity;
                            int batchIndex = 1;

                            while (remaining > 0)
                            {
                                decimal currentBatchQty = Math.Min(remaining, (decimal)batchSize);
                                remaining -= currentBatchQty;

                                var batch = new ProductBatch
                                {
                                    ProductId = model.ProductId,
                                    BatchNumber = $"{baseBatchNo}-{batchIndex}",
                                    ReceivingDate = DateTime.UtcNow,
                                    ManufacturingDate = DateTime.UtcNow,
                                    ExpiryDate = expiryDate,
                                    TotalQuantityReceived = currentBatchQty,
                                    CostPriceAtBatch = model.UnitCost > 0 ? model.UnitCost : product.CostPrice,
                                    Status = (expiryDate.HasValue && expiryDate.Value < DateTime.UtcNow) ? "Expired" : "Active",
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow,
                                    Notes = string.IsNullOrEmpty(model.Notes) ? "Product Opening Entry (Split)" : model.Notes
                                };
                                await _unitOfWork.ProductBatches.AddAsync(batch);
                                await _unitOfWork.SaveChangesAsync();

                                await _unitOfWork.BatchInventories.AddAsync(new BatchInventory
                                {
                                    BatchId = batch.BatchId,
                                    LocationId = model.LocationId,
                                    AvailableQuantity = currentBatchQty,
                                    DamagedQuantity = 0,
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                });

                                batchIndex++;
                            }
                        }
                        else
                        {
                            var batch = new ProductBatch
                            {
                                ProductId = model.ProductId,
                                BatchNumber = baseBatchNo,
                                ReceivingDate = DateTime.UtcNow,
                                ManufacturingDate = DateTime.UtcNow,
                                ExpiryDate = expiryDate,
                                TotalQuantityReceived = model.Quantity,
                                CostPriceAtBatch = model.UnitCost > 0 ? model.UnitCost : product.CostPrice,
                                Status = (expiryDate.HasValue && expiryDate.Value < DateTime.UtcNow) ? "Expired" : "Active",
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow,
                                Notes = string.IsNullOrEmpty(model.Notes) ? "Product Opening Entry" : model.Notes
                            };
                            await _unitOfWork.ProductBatches.AddAsync(batch);
                            await _unitOfWork.SaveChangesAsync();

                            await _unitOfWork.BatchInventories.AddAsync(new BatchInventory
                            {
                                BatchId = batch.BatchId,
                                LocationId = model.LocationId,
                                AvailableQuantity = model.Quantity,
                                DamagedQuantity = 0,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            });
                        }
                    }

                    // 3. Stock Movement Log
                    var movement = new StockMovement
                    {
                        ProductId = model.ProductId,
                        LocationId = model.LocationId,
                        Quantity = model.Quantity,
                        MovementType = "IN",
                        ReferenceNumber = "OPENING-STOCK",
                        Notes = string.IsNullOrEmpty(model.Notes) 
                            ? $"Product Opening Setup stock added. (Cost: {model.UnitCost:C2})" 
                            : model.Notes,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = currentUserId
                    };
                    await _unitOfWork.StockMovements.AddAsync(movement);

                    await _unitOfWork.SaveChangesAsync();

                    // --- GL ENTRY FOR PRODUCT OPENING STOCK ---
                    decimal openingCost = model.UnitCost > 0 ? model.UnitCost : product.CostPrice;
                    decimal openingTotalValue = model.Quantity * openingCost;
                    if (openingTotalValue > 0)
                    {
                        var invAcc    = await GetAccountCodeFromSetupAsync("Inventory", "AST-INV-001");
                        var equityAcc = "EQU-3000";
                        var opLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                        {
                            (invAcc,    openingTotalValue, 0), // Debit Inventory
                            (equityAcc, 0, openingTotalValue)  // Credit Equity
                        };
                        await AutoPostVoucherAsync("JV", "OPENING-STOCK",
                            $"Product Opening Stock Setup: {product.ProductName} (Qty: {model.Quantity})", opLines, currentUserId);
                    }

                    await _unitOfWork.CommitTransactionAsync();

                    return Json(new { success = true, message = "Product opening stock configured successfully." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }
        #endregion

        #region Warehouse Stock Transfer
        [HttpGet]
        public async Task<IActionResult> TransferList()
        {
            var transfers = await _unitOfWork.StockTransfers.GetAllAsync();
            var locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.LocationDict = locations.ToDictionary(l => l.LocationId, l => l.LocationName);
            
            return View(transfers.OrderByDescending(t => t.TransferDate).ToList());
        }

        [HttpGet]
        public async Task<IActionResult> TransferForm()
        {
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetLocationProducts(int locationId)
        {
            var inventories = (await _unitOfWork.Inventories.GetAllAsync())
                .Where(i => i.LocationId == locationId && i.AvailableQuantity > 0)
                .ToList();
            var products = await _unitOfWork.Products.GetAllAsync();
            
            var batchInventories = (await _unitOfWork.BatchInventories.GetAllAsync())
                .Where(bi => bi.LocationId == locationId && bi.AvailableQuantity > 0)
                .ToList();
            var batches = await _unitOfWork.ProductBatches.GetAllAsync();

            var result = inventories.Select(inv => {
                var prod = products.FirstOrDefault(p => p.ProductId == inv.ProductId);
                if (prod == null) return null;

                var prodBatches = batchInventories
                    .Where(bi => {
                        var b = batches.FirstOrDefault(x => x.BatchId == bi.BatchId);
                        return b != null && b.ProductId == inv.ProductId;
                    })
                    .Select(bi => {
                        var b = batches.First(x => x.BatchId == bi.BatchId);
                        return new {
                            batchId = b.BatchId,
                            batchNumber = b.BatchNumber,
                            availableQuantity = bi.AvailableQuantity,
                            expiryDate = b.ExpiryDate?.ToString("yyyy-MM-dd"),
                            costPrice = b.CostPriceAtBatch
                        };
                    }).ToList();

                return new {
                    productId = prod.ProductId,
                    productName = prod.ProductName,
                    productCode = prod.ProductCode,
                    sku = prod.Sku,
                    costPrice = prod.CostPrice,
                    availableQuantity = inv.AvailableQuantity,
                    trackBatches = prod.TrackBatches,
                    batches = prodBatches
                };
            }).Where(x => x != null).ToList();

            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> SaveStockTransfer([FromBody] StockTransferSaveModel model)
        {
            if (model == null || model.FromLocationId <= 0 || model.ToLocationId <= 0 || !model.Details.Any())
            {
                return Json(new { success = false, message = "Invalid transfer data or no items provided." });
            }

            if (model.FromLocationId == model.ToLocationId)
            {
                return Json(new { success = false, message = "Source and Target locations cannot be the same." });
            }

            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                    var transfer = new StockTransfer
                    {
                        TransferNumber = "TR-" + DateTime.UtcNow.Ticks.ToString().Substring(10),
                        FromLocationId = model.FromLocationId,
                        ToLocationId = model.ToLocationId,
                        TransferDate = DateTime.UtcNow,
                        Status = "In Transit",
                        InitiatedBy = currentUserId,
                        Notes = model.Notes,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _unitOfWork.StockTransfers.AddAsync(transfer);
                    await _unitOfWork.SaveChangesAsync();

                    decimal totalCost = 0;

                    foreach (var detail in model.Details)
                    {
                        if (detail.Quantity <= 0) continue;

                        var prod = await _unitOfWork.Products.GetByIdAsync(detail.ProductId);
                        if (prod == null) continue;

                        var inventory = (await _unitOfWork.Inventories.GetAllAsync())
                            .FirstOrDefault(i => i.ProductId == detail.ProductId && i.LocationId == model.FromLocationId);

                        if (inventory == null || inventory.AvailableQuantity < detail.Quantity)
                        {
                            throw new Exception($"Insufficient stock for product '{prod.ProductName}' at source location.");
                        }

                        inventory.AvailableQuantity -= detail.Quantity;
                        inventory.TotalQuantity -= detail.Quantity;
                        inventory.UpdatedAt = DateTime.UtcNow;
                        _unitOfWork.Inventories.Update(inventory);

                        if (prod.TrackBatches && detail.BatchId.HasValue)
                        {
                            var batchInv = (await _unitOfWork.BatchInventories.GetAllAsync())
                                .FirstOrDefault(bi => bi.BatchId == detail.BatchId.Value && bi.LocationId == model.FromLocationId);

                            if (batchInv == null || batchInv.AvailableQuantity < detail.Quantity)
                            {
                                throw new Exception($"Insufficient batch stock for product '{prod.ProductName}' at source location.");
                            }

                            batchInv.AvailableQuantity -= detail.Quantity;
                            batchInv.UpdatedAt = DateTime.UtcNow;
                            _unitOfWork.BatchInventories.Update(batchInv);
                        }

                        var transferDetail = new StockTransferDetail
                        {
                            TransferId = transfer.TransferId,
                            ProductId = detail.ProductId,
                            BatchId = detail.BatchId,
                            QuantitySent = detail.Quantity,
                            UnitCost = detail.UnitCost > 0 ? detail.UnitCost : prod.CostPrice
                        };

                        await _unitOfWork.StockTransferDetails.AddAsync(transferDetail);

                        totalCost += (transferDetail.UnitCost ?? 0) * detail.Quantity;

                        var movementOut = new StockMovement
                        {
                            ProductId = detail.ProductId,
                            LocationId = model.FromLocationId,
                            Quantity = detail.Quantity,
                            MovementType = "OUT",
                            ReferenceNumber = transfer.TransferNumber,
                            Notes = $"Stock Transfer OUT to Location #{model.ToLocationId}",
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = currentUserId
                        };
                        await _unitOfWork.StockMovements.AddAsync(movementOut);
                    }

                    transfer.TotalCost = totalCost;
                    _unitOfWork.StockTransfers.Update(transfer);

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();

                    return Json(new { success = true, message = "Stock transfer initiated successfully. Status: In Transit." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> ReceiveStockTransfer(int transferId)
        {
            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    var transfer = await _unitOfWork.StockTransfers.GetByIdAsync(transferId);
                    if (transfer == null)
                    {
                        return Json(new { success = false, message = "Transfer not found." });
                    }

                    if (transfer.Status == "Completed")
                    {
                        return Json(new { success = false, message = "Transfer already completed." });
                    }

                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                    var details = (await _unitOfWork.StockTransferDetails.GetAllAsync())
                        .Where(d => d.TransferId == transferId)
                        .ToList();

                    var products = await _unitOfWork.Products.GetAllAsync();

                    foreach (var item in details)
                    {
                        var prod = products.FirstOrDefault(p => p.ProductId == item.ProductId);
                        
                        var inventory = (await _unitOfWork.Inventories.GetAllAsync())
                            .FirstOrDefault(i => i.ProductId == item.ProductId && i.LocationId == transfer.ToLocationId);

                        if (inventory != null)
                        {
                            inventory.AvailableQuantity += item.QuantitySent;
                            inventory.TotalQuantity += item.QuantitySent;
                            inventory.UpdatedAt = DateTime.UtcNow;
                            _unitOfWork.Inventories.Update(inventory);
                        }
                        else
                        {
                            inventory = new Inventory
                            {
                                ProductId = item.ProductId,
                                LocationId = transfer.ToLocationId,
                                AvailableQuantity = item.QuantitySent,
                                DamagedQuantity = 0,
                                TotalQuantity = item.QuantitySent,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            };
                            await _unitOfWork.Inventories.AddAsync(inventory);
                        }

                        if (prod != null && prod.TrackBatches && item.BatchId.HasValue)
                        {
                            var batchInv = (await _unitOfWork.BatchInventories.GetAllAsync())
                                .FirstOrDefault(bi => bi.BatchId == item.BatchId.Value && bi.LocationId == transfer.ToLocationId);

                            if (batchInv != null)
                            {
                                batchInv.AvailableQuantity += item.QuantitySent;
                                batchInv.UpdatedAt = DateTime.UtcNow;
                                _unitOfWork.BatchInventories.Update(batchInv);
                            }
                            else
                            {
                                batchInv = new BatchInventory
                                {
                                    BatchId = item.BatchId.Value,
                                    LocationId = transfer.ToLocationId,
                                    AvailableQuantity = item.QuantitySent,
                                    DamagedQuantity = 0,
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                };
                                await _unitOfWork.BatchInventories.AddAsync(batchInv);
                            }
                        }

                        item.QuantityReceived = item.QuantitySent;
                        _unitOfWork.StockTransferDetails.Update(item);

                        var movementIn = new StockMovement
                        {
                            ProductId = item.ProductId,
                            LocationId = transfer.ToLocationId,
                            Quantity = item.QuantitySent,
                            MovementType = "IN",
                            ReferenceNumber = transfer.TransferNumber,
                            Notes = $"Stock Transfer IN from Location #{transfer.FromLocationId}",
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = currentUserId
                        };
                        await _unitOfWork.StockMovements.AddAsync(movementIn);
                    }

                    transfer.Status = "Completed";
                    transfer.ActualDelivery = DateTime.UtcNow;
                    transfer.ReceivedBy = currentUserId;
                    _unitOfWork.StockTransfers.Update(transfer);

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();

                    return Json(new { success = true, message = "Stock transfer received and processed successfully." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetTransferDetails(int id)
        {
            var details = (await _unitOfWork.StockTransferDetails.GetAllAsync())
                .Where(d => d.TransferId == id)
                .ToList();
            
            var products = await _unitOfWork.Products.GetAllAsync();
            var batches = await _unitOfWork.ProductBatches.GetAllAsync();

            var result = details.Select(d => new {
                productName = products.FirstOrDefault(p => p.ProductId == d.ProductId)?.ProductName ?? "Unknown",
                batchNumber = d.BatchId.HasValue ? batches.FirstOrDefault(b => b.BatchId == d.BatchId.Value)?.BatchNumber : "N/A",
                quantitySent = d.QuantitySent,
                quantityReceived = d.QuantityReceived ?? 0,
                unitCost = d.UnitCost ?? 0
            });

            return Json(result);
        }
        #endregion

        #region Production / Assembly
        [HttpGet]
        public async Task<IActionResult> ProductionList()
        {
            var data = await _unitOfWork.ProductionEntries.AsQueryable()
                .Include(p => p.Product)
                .Include(p => p.Location)
                .Include(p => p.Batch)
                .Include(p => p.CreatedByNavigation)
                .OrderByDescending(p => p.ProductionDate)
                .ToListAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> ProductionForm()
        {
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            var products = await _unitOfWork.Products.GetAllAsync();
            ViewBag.FinishedGoods = products
                .Where(p => p.IsActive && (p.ProductType == "FinishedGood" || p.ProductType == "ProductionItem"))
                .OrderBy(p => p.ProductName)
                .ToList();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetNextBatchNumber(int productId)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null)
                return Json(new { success = false, batchNumber = "" });

            // Format: BATCH-{ProductCode}-{YYYYMM}-{seq:D4}
            var yearMonth = DateTime.UtcNow.ToString("yyyyMM");
            var prefix = $"BATCH-{product.ProductCode}-{yearMonth}-";

            // Get all existing batches for this product this month
            var allBatches = await _unitOfWork.Batches.FindAsync(b => b.ProductId == productId && b.BatchNumber.StartsWith(prefix));

            int nextSeq = 1;
            if (allBatches != null && allBatches.Any())
            {
                var maxSeq = allBatches
                    .Select(b =>
                    {
                        var suffix = b.BatchNumber.Substring(prefix.Length);
                        return int.TryParse(suffix, out int n) ? n : 0;
                    })
                    .Max();
                nextSeq = maxSeq + 1;
            }

            // Also check across ALL months to get global sequence if needed
            var allProductBatches = await _unitOfWork.Batches.FindAsync(b => b.ProductId == productId);
            int globalNextSeq = (allProductBatches?.Count ?? 0) + 1;

            var batchNumber = $"{prefix}{nextSeq:D4}";
            return Json(new { success = true, batchNumber });
        }


        [HttpGet]
        public async Task<IActionResult> GetProductRecipe(int productId, int locationId)
        {
            var bomItems = await _unitOfWork.BillOfMaterials.AsQueryable()
                .Where(b => b.ParentProductId == productId)
                .Include(b => b.ComponentProduct)
                .ToListAsync();

            var result = new List<object>();

            foreach (var item in bomItems)
            {
                var inventory = (await _unitOfWork.Inventories.FindAsync(i => i.ProductId == item.ComponentProductId && i.LocationId == locationId)).FirstOrDefault();
                result.Add(new
                {
                    componentProductId = item.ComponentProductId,
                    componentName = item.ComponentProduct.ProductName,
                    componentCode = item.ComponentProduct.ProductCode,
                    unitOfMeasure = item.ComponentProduct.UnitOfMeasure ?? "Piece",
                    quantityNeededPerUnit = item.Quantity,
                    availableQuantity = inventory?.AvailableQuantity ?? 0
                });
            }

            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessProduction([FromBody] ProductionSaveModel model)
        {
            if (model == null || model.Quantity <= 0)
                return Json(new { success = false, message = "Invalid production data." });

            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(model.ProductId);
                    if (product == null)
                        return Json(new { success = false, message = "Product not found." });

                    var bomItems = await _unitOfWork.BillOfMaterials.AsQueryable()
                        .Where(b => b.ParentProductId == model.ProductId)
                        .Include(b => b.ComponentProduct)
                        .ToListAsync();

                    if (!bomItems.Any())
                        return Json(new { success = false, message = "This product has no recipe (BOM) defined." });

                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                    // 1. Validation: Check if there's enough stock of all components at this location
                    foreach (var item in bomItems)
                    {
                        var neededQty = item.Quantity * model.Quantity;
                        var inventory = (await _unitOfWork.Inventories.FindAsync(i => i.ProductId == item.ComponentProductId && i.LocationId == model.LocationId)).FirstOrDefault();
                        var available = inventory?.AvailableQuantity ?? 0;

                        if (available < neededQty)
                        {
                            return Json(new { success = false, message = $"Insufficient stock for recipe component '{item.ComponentProduct.ProductName}'. Required: {neededQty:N4}, Available: {available:N4}." });
                        }
                    }

                    await _unitOfWork.BeginTransactionAsync();

                    // Generate a production number
                    var count = (await _unitOfWork.ProductionEntries.CountAsync()) + 1;
                    var productionNumber = $"PROD-{DateTime.UtcNow:yyyyMMdd}-{count:D4}";

                    // 2. Handle batch creation if output product tracks batches
                    ProductBatch? outputBatch = null;
                    if (product.TrackBatches)
                    {
                        if (string.IsNullOrEmpty(model.BatchNumber))
                        {
                            throw new Exception("Batch Number is required for this product.");
                        }

                        // Check if batch number already exists for this product
                        var existingBatch = (await _unitOfWork.Batches.FindAsync(b => b.ProductId == model.ProductId && b.BatchNumber == model.BatchNumber)).FirstOrDefault();
                        if (existingBatch != null)
                        {
                            outputBatch = existingBatch;
                            outputBatch.TotalQuantityReceived += model.Quantity;
                            outputBatch.UpdatedAt = DateTime.UtcNow;
                            _unitOfWork.ProductBatches.Update(outputBatch);
                        }
                        else
                        {
                            outputBatch = new ProductBatch
                            {
                                ProductId = model.ProductId,
                                BatchNumber = model.BatchNumber,
                                ManufacturingDate = DateTime.UtcNow,
                                ReceivingDate = DateTime.UtcNow,
                                ExpiryDate = model.ExpiryDate,
                                TotalQuantityReceived = model.Quantity,
                                CostPriceAtBatch = product.CostPrice,
                                Status = "Active",
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow,
                                Notes = $"Produced via run {productionNumber}"
                            };
                            await _unitOfWork.ProductBatches.AddAsync(outputBatch);
                            await _unitOfWork.SaveChangesAsync(); // Get BatchId
                        }
                    }

                    // 3. Consume components from stock
                    foreach (var item in bomItems)
                    {
                        var neededQty = item.Quantity * model.Quantity;
                        
                        // Decrement main inventory
                        var compInv = (await _unitOfWork.Inventories.FindAsync(i => i.ProductId == item.ComponentProductId && i.LocationId == model.LocationId)).FirstOrDefault();
                        if (compInv != null)
                        {
                            compInv.AvailableQuantity -= neededQty;
                            compInv.TotalQuantity -= neededQty;
                            compInv.UpdatedAt = DateTime.UtcNow;
                            _unitOfWork.Inventories.Update(compInv);
                        }

                        // Handle batch deduction for components if component product tracks batches (FEFO)
                        if (item.ComponentProduct.TrackBatches)
                        {
                            var remainingToDeduct = neededQty;
                            var activeBatches = (await _unitOfWork.Batches.GetActiveBatchesAsync(item.ComponentProductId))
                                .OrderBy(b => b.ExpiryDate).ToList();

                            foreach (var batch in activeBatches)
                            {
                                if (remainingToDeduct <= 0) break;

                                var batchInv = (await _unitOfWork.BatchInventories.FindAsync(bi => bi.BatchId == batch.BatchId && bi.LocationId == model.LocationId)).FirstOrDefault();
                                if (batchInv != null && batchInv.AvailableQuantity > 0)
                                {
                                    var deductQty = Math.Min(remainingToDeduct, batchInv.AvailableQuantity);
                                    batchInv.AvailableQuantity -= deductQty;
                                    batchInv.UpdatedAt = DateTime.UtcNow;
                                    _unitOfWork.BatchInventories.Update(batchInv);

                                    remainingToDeduct -= deductQty;
                                }
                            }

                            if (remainingToDeduct > 0)
                            {
                                throw new Exception($"Insufficient stock in component batches for '{item.ComponentProduct.ProductName}'. Missing: {remainingToDeduct:N4}");
                            }
                        }

                        // Create component stock movement (OUT)
                        await _unitOfWork.StockMovements.AddAsync(new StockMovement
                        {
                            ProductId = item.ComponentProductId,
                            LocationId = model.LocationId,
                            Quantity = neededQty,
                            MovementType = "OUT",
                            ReferenceNumber = productionNumber,
                            Notes = $"Component Consumption for {product.ProductName}",
                            CreatedBy = currentUserId,
                            CreatedAt = DateTime.UtcNow
                        });
                    }

                    // 4. Add finished good to stock
                    var finishedInv = (await _unitOfWork.Inventories.FindAsync(i => i.ProductId == model.ProductId && i.LocationId == model.LocationId)).FirstOrDefault();
                    if (finishedInv != null)
                    {
                        finishedInv.AvailableQuantity += model.Quantity;
                        finishedInv.TotalQuantity += model.Quantity;
                        finishedInv.UpdatedAt = DateTime.UtcNow;
                        _unitOfWork.Inventories.Update(finishedInv);
                    }
                    else
                    {
                        await _unitOfWork.Inventories.AddAsync(new Inventory
                        {
                            ProductId = model.ProductId,
                            LocationId = model.LocationId,
                            AvailableQuantity = model.Quantity,
                            TotalQuantity = model.Quantity,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }

                    // Create output batch inventory if applicable
                    if (product.TrackBatches && outputBatch != null)
                    {
                        var outputBatchInv = (await _unitOfWork.BatchInventories.FindAsync(bi => bi.BatchId == outputBatch.BatchId && bi.LocationId == model.LocationId)).FirstOrDefault();
                        if (outputBatchInv != null)
                        {
                            outputBatchInv.AvailableQuantity += model.Quantity;
                            outputBatchInv.UpdatedAt = DateTime.UtcNow;
                            _unitOfWork.BatchInventories.Update(outputBatchInv);
                        }
                        else
                        {
                            await _unitOfWork.BatchInventories.AddAsync(new BatchInventory
                            {
                                BatchId = outputBatch.BatchId,
                                LocationId = model.LocationId,
                                AvailableQuantity = model.Quantity,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            });
                        }
                    }

                    // Create finished good stock movement (IN)
                    await _unitOfWork.StockMovements.AddAsync(new StockMovement
                    {
                        ProductId = model.ProductId,
                        LocationId = model.LocationId,
                        Quantity = model.Quantity,
                        MovementType = "IN",
                        BatchId = outputBatch?.BatchId,
                        ReferenceNumber = productionNumber,
                        Notes = $"Production Output",
                        CreatedBy = currentUserId,
                        CreatedAt = DateTime.UtcNow
                    });

                    // 5. Log Production Entry
                    var entry = new ProductionEntry
                    {
                        ProductionNumber = productionNumber,
                        ProductId = model.ProductId,
                        LocationId = model.LocationId,
                        Quantity = model.Quantity,
                        BatchId = outputBatch?.BatchId,
                        ProductionDate = DateTime.UtcNow,
                        Notes = model.Notes,
                        CreatedBy = currentUserId,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.ProductionEntries.AddAsync(entry);

                    // 6. Write Audit Log
                    await _unitOfWork.AuditLogs.AddAsync(new AuditLog
                    {
                        UserId = currentUserId,
                        Action = "Production Run",
                        TableName = "ProductionEntries",
                        NewValue = $"Production run #{productionNumber} of product {product.ProductName} ({model.Quantity:N2} units) logged.",
                        CreatedAt = DateTime.UtcNow
                    });

                    await _unitOfWork.CommitTransactionAsync();
                    return Json(new { success = true, message = $"Production run {productionNumber} processed successfully." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }
        #endregion

        #region Operational Expenses
        [HttpGet]
        public async Task<IActionResult> ExpenseForm()
        {
            var accounts = await _unitOfWork.ChartOfAccounts.GetAllAsync();
            
            // Expense Accounts (Parent = EXP-5000 or AccountType == "Expense")
            ViewBag.ExpenseAccounts = accounts
                .Where(a => a.IsActive && (a.AccountType == "Expense" || a.AccountType == "Expenses" || a.ParentAccountNo == "EXP-5000"))
                .OrderBy(a => a.AccountCode)
                .ToList();

            return View(new ExpenseSaveDto { ExpenseDate = DateTime.Today.ToString("yyyy-MM-dd"), PaymentMethod = "Cash" });
        }

        [HttpPost]
        public async Task<IActionResult> SaveExpense([FromBody] ExpenseSaveDto model)
        {
            if (model == null || model.Amount <= 0 || model.ExpenseAccountId <= 0)
            {
                return Json(new { success = false, message = "Amount must be greater than 0, and Expense Type must be selected." });
            }

            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    var accounts = await _unitOfWork.ChartOfAccounts.GetAllAsync();
                    var expenseTypeAccount = accounts.FirstOrDefault(a => a.AccountId == model.ExpenseAccountId);

                    if (expenseTypeAccount == null) return Json(new { success = false, message = "Expense Type not found." });

                    // Resolve accounts from AccountSetup
                    var expenseAccCode = await GetAccountCodeFromSetupAsync("Expense", "EXP-MIS-001");
                    var paymentAccCode = (model.PaymentMethod ?? "Cash").Equals("Bank", StringComparison.OrdinalIgnoreCase)
                        ? await GetAccountCodeFromSetupAsync("Bank", "AST-BNK-001")
                        : await GetAccountCodeFromSetupAsync("Cash", "AST-CSH-001");

                    var debitAccount = accounts.FirstOrDefault(a => a.AccountCode == expenseAccCode);
                    var creditAccount = accounts.FirstOrDefault(a => a.AccountCode == paymentAccCode);

                    if (debitAccount == null) return Json(new { success = false, message = $"Main Expense Account ({expenseAccCode}) not found in Chart of Accounts." });
                    if (creditAccount == null) return Json(new { success = false, message = $"Payment Account ({paymentAccCode}) not found in Chart of Accounts." });

                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                    // 1. Generate reference and voucher numbers
                    var date = string.IsNullOrEmpty(model.ExpenseDate) ? DateTime.Today : DateTime.Parse(model.ExpenseDate);
                    var count = (await _unitOfWork.Vouchers.FindAsync(v => v.VoucherType == "JV")).Count() + 1;
                    // Suffix the specific sub-ledger account code (expenseTypeAccount.AccountCode) to routing key
                    var referenceNumber = $"EXP-{date:yyyyMMdd}-{count:D4}:{expenseTypeAccount.AccountCode}";

                    // 2. Post JV Voucher (Dr Expense, Cr Cash/Bank)
                    var narration = $"Expense ({expenseTypeAccount.AccountName}): {model.Description}";
                    if (!string.IsNullOrEmpty(model.InvoiceNo))
                    {
                        narration += $" | Inv No: {model.InvoiceNo}";
                    }

                    var vLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                    {
                        (debitAccount.AccountCode, model.Amount, 0),             // Dr Expense Account
                        (creditAccount.AccountCode, 0,            model.Amount)   // Cr Payment Account
                    };

                    var voucher = await AutoPostVoucherAsync("JV", referenceNumber, narration, vLines, currentUserId);

                    if (voucher == null)
                    {
                        throw new Exception("Failed to auto-post voucher.");
                    }

                    // 3. Log Audit Log
                    await _unitOfWork.AuditLogs.AddAsync(new AuditLog
                    {
                        UserId = currentUserId,
                        Action = "Record Expense",
                        TableName = "Vouchers",
                        NewValue = $"Operational expense of {model.Amount:C2} posted to {debitAccount.AccountName} from {creditAccount.AccountName}. Type: {expenseTypeAccount.AccountName}.",
                        CreatedAt = DateTime.UtcNow
                    });

                    await _unitOfWork.CommitTransactionAsync();
                    return Json(new { success = true, message = $"Expense recorded successfully. Voucher {voucher.VoucherNumber} generated." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }
        #endregion
    }

    public class ExpenseSaveDto
    {
        public int ExpenseAccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string? ExpenseDate { get; set; }
        public string? InvoiceNo { get; set; }
        public string? PaymentMethod { get; set; }
    }

    public class ProductOpeningModel
    {
        public int ProductId { get; set; }
        public int LocationId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Notes { get; set; }
    }

    public class StockTransferSaveModel
    {
        public int FromLocationId { get; set; }
        public int ToLocationId { get; set; }
        public string? Notes { get; set; }
        public List<StockTransferDetailSaveModel> Details { get; set; } = new List<StockTransferDetailSaveModel>();
    }

    public class StockTransferDetailSaveModel
    {
        public int ProductId { get; set; }
        public int? BatchId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
    }

    public class ProductionSaveModel
    {
        public int LocationId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Notes { get; set; }
    }
}
