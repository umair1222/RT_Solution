using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace RT_Solution.Controllers
{
    public class PurchaseInvoiceController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public PurchaseInvoiceController(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _unitOfWork.PurchaseInvoices.GetAllAsync();
            // We need to include Supplier and PurchaseOrder for the list
            // Since we are using generic repo, we might need a better way or just fetch them separately
            // For now let's try to get them manually or update the repo
            
            var invoices = (await _unitOfWork.PurchaseInvoices.GetAllAsync()).ToList();
            var suppliers = (await _unitOfWork.Suppliers.GetAllAsync()).ToDictionary(s => s.SupplierId);
            
            ViewBag.Suppliers = suppliers;
            return View(invoices);
        }

        public async Task<IActionResult> Details(int id)
        {
            var invoice = (await _unitOfWork.PurchaseInvoices.GetAllAsync())
                .FirstOrDefault(i => i.InvoiceId == id);
            
            if (invoice == null) return NotFound();

            ViewBag.Supplier = (await _unitOfWork.Suppliers.GetAllAsync()).FirstOrDefault(s => s.SupplierId == invoice.SupplierId);
            ViewBag.Details = (await _unitOfWork.PurchaseInvoiceDetails.GetAllAsync())
                .Where(d => d.InvoiceId == id).ToList();
            ViewBag.Products = (await _unitOfWork.Products.GetAllAsync()).ToDictionary(p => p.ProductId);

            return View(invoice);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            return await _unitOfWork.ExecuteStrategyAsync<IActionResult>(async () =>
            {
                await _unitOfWork.BeginTransactionAsync();
                try
                {
                    var invoice = (await _unitOfWork.PurchaseInvoices.GetAllAsync()).FirstOrDefault(i => i.InvoiceId == id);
                    if (invoice == null) return Json(new { success = false, message = "Invoice not found" });

                    if (invoice.Status != "Pending")
                        return Json(new { success = false, message = "Only pending invoices can be approved." });

                    // 1. Update Status
                    invoice.Status = "Approved";
                    invoice.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.PurchaseInvoices.Update(invoice);

                    // 2. Auto-Post Voucher (JV)
                    int currentUserId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");
                    var supplier = (await _unitOfWork.Suppliers.GetAllAsync()).FirstOrDefault(s => s.SupplierId == invoice.SupplierId);
                    var invAcc = await GetAccountCodeFromSetupAsync("Inventory", "AST-INV-001");
                    
                    string supplierAcc = "AP-S-" + supplier?.SupplierCode;
                    if (supplier != null && supplier.AccountId.HasValue)
                    {
                        var acc = await _unitOfWork.ChartOfAccounts.GetByIdAsync(supplier.AccountId.Value);
                        if (acc != null)
                        {
                            supplierAcc = acc.AccountCode;
                        }
                    }

                    var vLines = new List<(string AccCode, decimal Debit, decimal Credit)>
                    {
                        (invAcc, invoice.TotalAmount, 0), // Debit Inventory
                        (supplierAcc, 0, invoice.TotalAmount) // Credit Supplier
                    };

                    await AutoPostVoucherAsync("JV", invoice.InvoiceNumber, $"Purchase Invoice Approved: {invoice.InvoiceNumber}", vLines, currentUserId);

                    await _unitOfWork.CommitTransactionAsync();
                    return Json(new { success = true, message = "Invoice Approved and Journal Voucher posted." });
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Json(new { success = false, message = "Approval failed: " + ex.Message });
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string reason)
        {
            var invoice = (await _unitOfWork.PurchaseInvoices.GetAllAsync()).FirstOrDefault(i => i.InvoiceId == id);
            if (invoice == null) return Json(new { success = false, message = "Invoice not found" });

            invoice.Status = "Rejected";
            invoice.Notes = (invoice.Notes ?? "") + " | Rejected Reason: " + reason;
            invoice.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.PurchaseInvoices.Update(invoice);
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, message = "Invoice Rejected." });
        }
    }
}
