using Microsoft.AspNetCore.Mvc;
using ImplementationLayer.UnitOfWork;
using DataBaseLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;
using RT_Solution.Model;
using Microsoft.AspNetCore.Http;

namespace RT_Solution.Controllers
{
    public class PurchaseOrderController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public PurchaseOrderController(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> PurchaseOrder()
        {
            try
            {
                var orders = await _unitOfWork.PurchaseOrders.GetAllAsync();
                var model = new PurchaseModel
                {
                    PurchaseOrders = orders.Select(order => new PurchaseOrderViewModel
                    {
                        PurchaseOrderId = order.PurchaseOrderId,
                        Ponumber = order.Ponumber,
                        SupplierName = order.SupplierId > 0 ? _unitOfWork.Suppliers.GetByIdAsync(order.SupplierId).Result.SupplierName : "N/A",
                        OrderDate = order.OrderDate,
                        ExpectedDelivery = order.ExpectedDelivery,
                        TotalAmount = order.TotalAmount,
                        Status = order.Postatus,
                        ApprovedBy = order.ApprovedBy,
                        ApprovedAt = order.ApprovedAt
                    }).OrderByDescending(x=>x.OrderDate).ToList(),
                    TotalOrders = orders.Count(),
                    TotalAmount = orders.Sum(p => p.TotalAmount)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading purchase orders: {ex.Message}";
                return View(new PurchaseModel());
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpsertPurchaseOrder([FromBody] PurchaseOrder model)
        {
            if (model == null || !model.PurchaseOrderDetails.Any())
                return Json(new { success = false, message = "Invalid data or no line items provided." });

            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                    // 0. Server-side Recalculation to ensure data integrity
                    decimal subTotal = 0;
                    foreach (var detail in model.PurchaseOrderDetails)
                    {
                        var product = await _unitOfWork.Products.GetByIdAsync(detail.ProductId);
                        if (product == null) continue;

                        decimal multiplier = product.Multiplier > 0 ? product.Multiplier : 1;
                        decimal baseTotal = detail.QuantityOrdered * detail.UnitPrice * multiplier;
                        
                        detail.DiscountAmount = (baseTotal * detail.DiscountPercentage) / 100;
                        detail.TaxAmount = (baseTotal * detail.TaxPercentage) / 100;
                        detail.LineTotal = baseTotal - detail.DiscountAmount + detail.TaxAmount;
                        
                        subTotal += detail.LineTotal;
                    }

                    model.DiscountAmount = (subTotal * model.DiscountPercentage) / 100;
                    model.TaxAmount = (subTotal * model.TaxPercentage) / 100;
                    model.TotalAmount = subTotal - model.DiscountAmount + model.TaxAmount??0;

                    if (model.PurchaseOrderId > 0)
                    {
                        var existing = await _unitOfWork.PurchaseOrders.GetByIdAsync(model.PurchaseOrderId);
                        if (existing == null) return Json(new { success = false, message = "Order not found." });

                        if (existing.Postatus == "Completed" || existing.Postatus == "Cancelled")
                            return Json(new { success = false, message = "Cannot edit completed or cancelled orders." });

                        existing.SupplierId = model.SupplierId;
                        existing.LocationId = model.LocationId;
                        existing.OrderDate = model.OrderDate;
                        existing.Notes = model.Notes;
                        existing.TotalAmount = model.TotalAmount;
                        existing.TaxAmount = model.TaxAmount;
                        existing.TaxPercentage = model.TaxPercentage;
                        existing.DiscountAmount = model.DiscountAmount;
                        existing.DiscountPercentage = model.DiscountPercentage;
                        existing.UpdatedAt = DateTime.UtcNow;

                        _unitOfWork.PurchaseOrders.Update(existing);

                        var oldDetails = (await _unitOfWork.PurchaseOrderDetails.GetAllAsync())
                            .Where(d => d.PurchaseOrderId == model.PurchaseOrderId).ToList();
                        
                        foreach (var old in oldDetails) _unitOfWork.PurchaseOrderDetails.Remove(old);
                        
                        foreach (var detail in model.PurchaseOrderDetails)
                        {
                            detail.PurchaseOrderId = model.PurchaseOrderId;
                            await _unitOfWork.PurchaseOrderDetails.AddAsync(detail);
                        }
                    }
                    else
                    {
                        var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
                        if (autoGen == "true" || string.IsNullOrEmpty(model.Ponumber) || model.Ponumber == "AUTO-GENERATED")
                        {
                            var today = DateTime.UtcNow;
                            var datePart = today.ToString("yyyyMMdd");
                            var count = (await _unitOfWork.PurchaseOrders.GetAllAsync()).Count() + 1;
                            model.Ponumber = $"PO-{datePart}-{count:D3}";
                        }

                        model.CreatedAt = DateTime.UtcNow;
                        model.UpdatedAt = DateTime.UtcNow;
                        model.Postatus = "Pending"; 
                        model.CreatedBy = currentUserId;
                        
                        await _unitOfWork.PurchaseOrders.AddAsync(model);

                        await _unitOfWork.AuditLogs.AddAsync(new AuditLog
                        {
                            UserId = currentUserId,
                            Action = "Create Purchase",
                            TableName = "PurchaseOrder",
                            NewValue = $"New PO #{model.Ponumber} created as Pending.",
                            CreatedAt = DateTime.UtcNow
                        });
                    }

                    await _unitOfWork.CommitTransactionAsync();
                    return Json(new { success = true, message = "Order saved successfully." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> ApprovePurchaseOrder(int id)
        {
            try
            {
                var order = await _unitOfWork.PurchaseOrders.GetByIdAsync(id);
                if (order == null) return Json(new { success = false, message = "Order not found" });

                if (order.Postatus != "Pending") return Json(new { success = false, message = "Only pending orders can be approved" });

                int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                order.Postatus = "Approved";
                order.ApprovedBy = currentUserId;
                order.ApprovedAt = DateTime.UtcNow;
                order.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.PurchaseOrders.Update(order);
                await _unitOfWork.SaveChangesAsync();

                return Json(new { success = true, message = "Purchase order approved. Awaiting receiving." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CancelPurchaseOrder(int id)
        {
            try
            {
                var order = await _unitOfWork.PurchaseOrders.GetByIdAsync(id);
                if (order == null) return Json(new { success = false, message = "Order not found" });

                if (order.Postatus == "Completed") return Json(new { success = false, message = "Cannot cancel completed orders" });

                order.Postatus = "Cancelled";
                order.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.PurchaseOrders.Update(order);
                await _unitOfWork.SaveChangesAsync();

                return Json(new { success = true, message = "Purchase order cancelled." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReceivedQuantitiesOrder([FromBody] List<PurchaseOrderDetail> details)
        {
            if (details == null || !details.Any()) return Json(new { success = false, message = "No data provided" });
            
            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                if (details.Any(d => d.QuantityReceived <= 0))
                    return Json(new { success = false, message = "All items must have a received quantity greater than 0." });

                try
                {
                    await _unitOfWork.BeginTransactionAsync();
                    foreach (var item in details)
                    {
                        var existing = await _unitOfWork.PurchaseOrderDetails.GetByIdAsync(item.DetailId);
                        if (existing != null)
                        {
                            existing.QuantityReceived = item.QuantityReceived;
                            _unitOfWork.PurchaseOrderDetails.Update(existing);
                        }
                    }
                    await _unitOfWork.CommitTransactionAsync();
                    return Json(new { success = true, message = "Received quantities updated." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = ex.Message });
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> ReceivePurchaseOrder([FromBody] ReceiveOrderModel model)
        {
            if (model == null || !model.Details.Any()) return Json(new { success = false, message = "No quantities provided." });

            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                await _unitOfWork.BeginTransactionAsync();
                try
                {
                    var id = model.OrderId;
                    var order = await _unitOfWork.PurchaseOrders.GetByIdAsync(id);
                    if (order == null) return Json(new { success = false, message = "Order not found" });

                    // 0. Update quantities first based on frontend data
                    foreach (var item in model.Details)
                    {
                        var existingDetail = await _unitOfWork.PurchaseOrderDetails.GetByIdAsync(item.DetailId);
                        if (existingDetail != null)
                        {
                            existingDetail.QuantityReceived = item.QuantityReceived;
                            existingDetail.DamagedQuantity = item.DamagedQuantity;
                            _unitOfWork.PurchaseOrderDetails.Update(existingDetail);
                        }
                    }
                    await _unitOfWork.SaveChangesAsync();
                    if (order == null) return Json(new { success = false, message = "Order not found" });

                    if (order.Postatus != "Approved" && order.Postatus != "Receiving Required") 
                        return Json(new { success = false, message = "Order must be approved before receiving" });

                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                    // 1. Create GRN
                    var grn = new GoodsReceiptNote
                    {
                        PurchaseOrderId = order.PurchaseOrderId,
                        LocationId = order.LocationId,
                        ReceiptDate = DateTime.UtcNow,
                        ReceivedBy = currentUserId,
                        Status = "Completed",
                        CreatedAt = DateTime.UtcNow,
                        GrnNumber = "GRN-" + DateTime.UtcNow.Ticks.ToString().Substring(10)
                    };
                    await _unitOfWork.GoodsReceiptNotes.AddAsync(grn);
                    await _unitOfWork.SaveChangesAsync();

                    // 2. Process Items and update Inventory
                    var details = (await _unitOfWork.PurchaseOrderDetails.GetAllAsync())
                        .Where(d => d.PurchaseOrderId == id).ToList();

                    if (!details.Any() || details.Any(d => d.QuantityReceived <= 0))
                        return Json(new { success = false, message = "Cannot finalize: Some items have 0 or missing received quantities. Please save valid quantities first." });

                    foreach (var item in details)
                    {
                        if (item.QuantityReceived <= 0) continue;

                        // Add GRN Detail
                        await _unitOfWork.GrnDetails.AddAsync(new GrnDetail
                        {
                            GrnId = grn.GrnId,
                            ProductId = item.ProductId,
                            ReceivedQuantity = item.QuantityReceived,
                            UnitPrice = item.UnitPrice
                        });

                        // Update Inventory (Available and Total)
                        var inventory = (await _unitOfWork.Inventories.GetAllAsync())
                            .FirstOrDefault(i => i.ProductId == item.ProductId && i.LocationId == order.LocationId);

                        if (inventory != null)
                        {
                            inventory.AvailableQuantity += (item.QuantityReceived - item.DamagedQuantity ?? 0);
                            inventory.DamagedQuantity += item.DamagedQuantity??0;
                            inventory.TotalQuantity += item.QuantityReceived;
                            inventory.UpdatedAt = DateTime.UtcNow;
                            _unitOfWork.Inventories.Update(inventory);
                        }
                        else
                        {
                            await _unitOfWork.Inventories.AddAsync(new Inventory
                            {
                                ProductId = item.ProductId,
                                LocationId = order.LocationId,
                                AvailableQuantity = item.QuantityReceived - item.DamagedQuantity ?? 0,
                                DamagedQuantity = item.DamagedQuantity ?? 0,
                                TotalQuantity = item.QuantityReceived,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            });
                        }

                        // --- AUTO-BATCH CREATION LOGIC ---
                        var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                        if (product != null && product.TrackBatches)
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

                            decimal qtyReceived = item.QuantityReceived;
                            decimal damagedQty = item.DamagedQuantity ?? 0;
                            int batchSize = product.BatchSize ?? 0;

                            if (batchSize > 0)
                            {
                                decimal remainingQty = qtyReceived;
                                decimal remainingDamaged = damagedQty;
                                int batchIndex = 1;

                                while (remainingQty > 0)
                                {
                                    decimal currentBatchQty = Math.Min(remainingQty, (decimal)batchSize);
                                    decimal currentBatchDamaged = Math.Min(remainingDamaged, currentBatchQty);

                                    remainingQty -= currentBatchQty;
                                    remainingDamaged -= currentBatchDamaged;

                                    var batch = new ProductBatch
                                    {
                                        ProductId = item.ProductId,
                                        BatchNumber = $"B-{grn.GrnNumber}-{item.ProductId}-{batchIndex}",
                                        ReceivingDate = DateTime.UtcNow,
                                        ManufacturingDate = DateTime.UtcNow,
                                        ExpiryDate = expiryDate,
                                        TotalQuantityReceived = currentBatchQty,
                                        CostPriceAtBatch = item.UnitPrice,
                                        Status = "Active",
                                        CreatedAt = DateTime.UtcNow,
                                        UpdatedAt = DateTime.UtcNow
                                    };
                                    await _unitOfWork.ProductBatches.AddAsync(batch);
                                    await _unitOfWork.SaveChangesAsync();

                                    await _unitOfWork.BatchInventories.AddAsync(new BatchInventory
                                    {
                                        BatchId = batch.BatchId,
                                        LocationId = order.LocationId,
                                        AvailableQuantity = currentBatchQty - currentBatchDamaged,
                                        DamagedQuantity = currentBatchDamaged,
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
                                    ProductId = item.ProductId,
                                    BatchNumber = "B-" + grn.GrnNumber + "-" + item.ProductId,
                                    ReceivingDate = DateTime.UtcNow,
                                    ManufacturingDate = DateTime.UtcNow,
                                    ExpiryDate = expiryDate,
                                    TotalQuantityReceived = qtyReceived,
                                    CostPriceAtBatch = item.UnitPrice,
                                    Status = "Active",
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                };
                                await _unitOfWork.ProductBatches.AddAsync(batch);
                                await _unitOfWork.SaveChangesAsync();

                                await _unitOfWork.BatchInventories.AddAsync(new BatchInventory
                                {
                                    BatchId = batch.BatchId,
                                    LocationId = order.LocationId,
                                    AvailableQuantity = qtyReceived - damagedQty,
                                    DamagedQuantity = damagedQty,
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                });
                            }
                        }
                        // --- END BATCH LOGIC ---

                        // Stock Movement Log
                        await _unitOfWork.StockMovements.AddAsync(new StockMovement
                        {
                            ProductId = item.ProductId,
                            LocationId = order.LocationId,
                            Quantity = item.QuantityReceived,
                            MovementType = "IN",
                            ReferenceNumber = grn.GrnNumber,
                            Notes = $"Received from PO #{order.Ponumber}" + (product != null && product.TrackBatches ? " (Batch Auto-Created)" : ""),
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = currentUserId
                        });
                    }

                    // 3. Mark Complete and Auto-Invoice
                    order.Postatus = "Completed";
                    order.ActualDelivery = DateTime.UtcNow;
                    order.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.PurchaseOrders.Update(order);

                    // Recalculate Invoice Total based on RECEIVED quantities
                    decimal invoiceSubTotal = 0;
                    foreach (var item in details)
                    {
                        var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                        decimal multiplier = product?.Multiplier > 0 ? product.Multiplier : 1;
                        invoiceSubTotal += item.QuantityReceived * item.UnitPrice * multiplier;
                    }

                    // Apply same tax/discount percentages from the order to the received subtotal
                    decimal invoiceDiscount = (invoiceSubTotal * order.DiscountPercentage) / 100;
                    decimal invoiceTax = (invoiceSubTotal * order.TaxPercentage) / 100;
                    decimal invoiceTotal = invoiceSubTotal - invoiceDiscount + invoiceTax;

                    var pInvoice = new PurchaseInvoice
                    {
                        InvoiceNumber = "PINV-" + DateTime.UtcNow.Ticks.ToString().Substring(10),
                        PurchaseOrderId = order.PurchaseOrderId,
                        SupplierId = order.SupplierId,
                        LocationId = order.LocationId,
                        InvoiceDate = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        TotalAmount = invoiceTotal,
                        Status = "Pending",
                        CreatedBy = currentUserId,
                        CreatedAt = DateTime.UtcNow,
                        Notes = $"Auto-generated from PO#{order.Ponumber}. Subtotal: {invoiceSubTotal:N2}"
                    };
                    await _unitOfWork.PurchaseInvoices.AddAsync(pInvoice);
                    await _unitOfWork.SaveChangesAsync();

                    foreach (var item in details)
                    {
                        if (item.QuantityReceived <= 0) continue;
                        var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                        decimal multiplier = product?.Multiplier > 0 ? product.Multiplier : 1;
                        await _unitOfWork.PurchaseInvoiceDetails.AddAsync(new PurchaseInvoiceDetail
                        {
                            InvoiceId = pInvoice.InvoiceId,
                            ProductId = item.ProductId,
                            Quantity = item.QuantityReceived,
                            UnitPrice = item.UnitPrice,
                            LineTotal = item.QuantityReceived * item.UnitPrice * multiplier
                        });
                    }
                    await _unitOfWork.SaveChangesAsync();

                    // --- AUTO-APPROVE INVOICE logic ---
                    bool autoApprove = (await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoApprove_PurchaseInvoice")) == "true";
                    if (autoApprove)
                    {
                        pInvoice.Status = "Approved";
                        pInvoice.UpdatedAt = DateTime.UtcNow;
                        _unitOfWork.PurchaseInvoices.Update(pInvoice);

                        var supplier = (await _unitOfWork.Suppliers.GetAllAsync()).FirstOrDefault(s => s.SupplierId == pInvoice.SupplierId);
                        var invAcc = await GetAccountCodeFromSetupAsync("Inventory", "AST-INV-001");
                        
                        // Resolve supplier account code safely
                        string supplierAcc;
                        if (supplier != null && supplier.AccountId.HasValue)
                        {
                            var acc = await _unitOfWork.ChartOfAccounts.GetByIdAsync(supplier.AccountId.Value);
                            supplierAcc = acc?.AccountCode ?? await GetAccountCodeFromSetupAsync("Payable", "LIA-AP-001");
                        }
                        else if (supplier != null && !string.IsNullOrEmpty(supplier.SupplierCode))
                        {
                            var code = "AP-S-" + supplier.SupplierCode;
                            var coaExists = (await _unitOfWork.ChartOfAccounts.FindAsync(a => a.AccountCode == code)).FirstOrDefault();
                            supplierAcc = coaExists != null ? code : await GetAccountCodeFromSetupAsync("Payable", "LIA-AP-001");
                        }
                        else
                        {
                            supplierAcc = await GetAccountCodeFromSetupAsync("Payable", "LIA-AP-001");
                        }

                        var vLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                        {
                            (invAcc, pInvoice.TotalAmount, 0), // Debit Inventory
                            (supplierAcc, 0, pInvoice.TotalAmount) // Credit Supplier
                        };
                        await AutoPostVoucherAsync("JV", pInvoice.InvoiceNumber, $"Auto-Approved Invoice: {pInvoice.InvoiceNumber}", vLines, currentUserId);

                    }

                    await _unitOfWork.CommitTransactionAsync();
                    return Json(new { success = true, message = "Inventory updated and Invoice generated successfully." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = "Processing Failed: " + ex.Message });
                }
            });
        }

        [HttpGet]
        public async Task<IActionResult> PurchaseOrderForm(int? id)
        {
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.Suppliers = await _unitOfWork.Suppliers.GetAllAsync();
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
                .Where(p => p.IsActive && (p.ProductType == "Standard" || string.IsNullOrEmpty(p.ProductType)))
                .OrderBy(p => p.ProductName)
                .ToList();
            
            var autoGen = await _unitOfWork.SystemSettings.GetSettingValueAsync("AutoGenerateCodes");
            ViewBag.AutoGenerateCodes = autoGen;
            
            // Pass Role to view for workflow buttons
            ViewBag.UserRole = HttpContext.Session.GetString("Role") ?? "Admin";

            if (id.HasValue && id > 0)
            {
                var order = await _unitOfWork.PurchaseOrders.GetOrderWithDetailsAsync(id.Value);
                if (order == null) return NotFound();
                
                return View(order);
            }

            var model = new PurchaseOrder { OrderDate = DateTime.UtcNow };
            if (autoGen == "true")
            {
                var count = (await _unitOfWork.PurchaseOrders.GetAllAsync()).Count() + 1;
                model.Ponumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{count:D3}";
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetProductVariants(int productId)
        {
            var variantsList = (await _unitOfWork.ProductVariants.FindAsync(v => v.ProductId == productId && v.IsActive)).ToList();
            var pricingTemplates = (await _unitOfWork.PricingTemplates.FindAsync(t => t.ProductId == productId && t.VariantId != null)).ToList();
            
            var variants = variantsList.Select(v => {
                var template = pricingTemplates.FirstOrDefault(t => t.VariantId == v.VariantId);
                return new
                {
                    v.VariantId,
                    v.VariantName,
                    v.VariantSku,
                    CostPrice = template != null ? template.CostPrice : (v.VariantCostPrice ?? 0),
                    SellingPrice = template != null ? template.SellingPrice : (v.VariantSellingPrice ?? 0)
                };
            })
            .OrderBy(v => v.VariantName)
            .ToList();
            return Json(variants);
        }
    }
}