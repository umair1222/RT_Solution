using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace RT_Solution.Controllers
{
    /// <summary>
    /// Base controller that automatically injects page-level CRUD permissions
    /// into ViewData before every view is rendered.
    ///
    /// Usage in views:
    ///   @{ var canAdd = (bool)(ViewData["CanAdd"] ?? false); }
    ///   @if (canAdd) { <button>Add</button> }
    /// </summary>
    public class BaseController : Controller
    {
        protected readonly IUnitOfWork _unitOfWork;

        public BaseController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Runs before every action result. Resolves the current user's permissions
        /// for this controller and stores them in ViewData.
        /// </summary>
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // ... (rest of existing code)
            var username = HttpContext.Session.GetString("UserId")
                           ?? HttpContext.Items["UserId"]?.ToString()
                           ?? context.HttpContext.Request.Cookies["UserId"];

            var controllerName = ControllerContext.ActionDescriptor.ControllerName;
            var actionName     = ControllerContext.ActionDescriptor.ActionName;

            UserPermissions permissions;

            if (!string.IsNullOrEmpty(username))
            {
                permissions = await _unitOfWork.MenuService
                    .GetUserPermissionsByUsernameAsync(int.Parse(username), controllerName, actionName);
            }
            else
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
                return;
            }

            ViewData["Permissions"] = permissions;
            ViewData["CanView"]     = permissions.CanView;
            ViewData["CanAdd"]      = permissions.CanAdd;
            ViewData["CanEdit"]     = permissions.CanEdit;
            ViewData["CanDelete"]   = permissions.CanDelete;

            await next();
        }

        protected async Task<string> GetAccountCodeFromSetupAsync(string key, string fallbackCode)
        {
            var setup = (await _unitOfWork.AccountSetups.FindAsync(s => s.AccountKey == key)).FirstOrDefault();
            if (setup != null)
            {
                var account = await _unitOfWork.ChartOfAccounts.GetByIdAsync(setup.AccountId);
                if (account != null)
                {
                    return account.AccountCode;
                }
            }

            var fallbackAccount = (await _unitOfWork.ChartOfAccounts.FindAsync(a => a.AccountCode == fallbackCode)).FirstOrDefault();
            if (fallbackAccount == null)
            {
                throw new System.Exception($"Accounting error: Dynamic account setup key '{key}' is missing, and fallback account code '{fallbackCode}' is not found in the Chart of Accounts.");
            }
            return fallbackAccount.AccountCode;
        }

        /// <summary>
        /// Posts Dr COGS / Cr Inventory for each sale detail line.
        /// Uses the product's CostPrice at time of sale. Safe to call inside an existing transaction.
        /// </summary>
        protected async Task PostCOGSForSaleAsync(IEnumerable<DataBaseLayer.Models.SaleDetail> details, string saleNumber, int userId)
        {
            decimal totalCost = 0;
            foreach (var item in details)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (product == null) continue;
                
                // Fetch cost from PricingTemplate if defined
                var template = (await _unitOfWork.PricingTemplates.FindAsync(pt => pt.ProductId == item.ProductId && pt.VariantId == null)).FirstOrDefault();
                decimal unitCost = template != null ? template.CostPrice : (product.CostPrice > 0 ? product.CostPrice : 0);
                
                decimal lineQty = item.Quantity;
                totalCost += lineQty * unitCost;
            }

            if (totalCost <= 0) return; // Nothing to post

            var cogsAcc = await GetAccountCodeFromSetupAsync("COGS", "EXP-COG-001");
            var inventoryAcc = await GetAccountCodeFromSetupAsync("Inventory", "AST-INV-001");

            var cogsLines = new List<(string AccCode, decimal Debit, decimal Credit)>
            {
                (cogsAcc,      totalCost, 0),         // Dr COGS
                (inventoryAcc, 0,         totalCost)  // Cr Inventory
            };

            await AutoPostVoucherAsync("JV", saleNumber, $"COGS for Sale: {saleNumber}", cogsLines, userId);
        }

        /// <summary>
        /// Posts Dr Inventory / Cr COGS for returned items (reversing COGS).
        /// </summary>
        protected async Task PostCOGSForReturnAsync(IEnumerable<DataBaseLayer.Models.ReturnDetail> details, string returnNumber, int userId)
        {
            decimal totalCost = 0;
            foreach (var item in details)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (product == null) continue;

                // Fetch cost from PricingTemplate if defined
                var template = (await _unitOfWork.PricingTemplates.FindAsync(pt => pt.ProductId == item.ProductId && pt.VariantId == null)).FirstOrDefault();
                decimal unitCost = template != null ? template.CostPrice : (product.CostPrice > 0 ? product.CostPrice : 0);

                decimal lineQty = item.Quantity;
                totalCost += lineQty * unitCost;
            }

            if (totalCost <= 0) return;

            var cogsAcc = await GetAccountCodeFromSetupAsync("COGS", "EXP-COG-001");
            var inventoryAcc = await GetAccountCodeFromSetupAsync("Inventory", "AST-INV-001");

            var cogsLines = new List<(string AccCode, decimal Debit, decimal Credit)>
            {
                (inventoryAcc, totalCost, 0),         // Dr Inventory
                (cogsAcc,      0,         totalCost)  // Cr COGS
            };

            await AutoPostVoucherAsync("JV", returnNumber, $"COGS Return: {returnNumber}", cogsLines, userId);
        }

        /// <summary>
        /// Creates a reversal (mirror) JV for a previous transaction.
        /// Each Debit becomes a Credit and vice versa.
        /// </summary>
        protected async Task AutoPostReversalVoucherAsync(string type, string originalRef, string narration,
            List<(string AccCode, decimal Debit, decimal Credit)> originalLines, int userId)
        {
            if (originalLines == null || !originalLines.Any()) return;

            // Swap debit/credit to reverse
            var reversalLines = originalLines
                .Select(l => (l.AccCode, l.Credit, l.Debit)) // swap Dr↔Cr
                .ToList();

            await AutoPostVoucherAsync(type, originalRef + "-REV", narration, reversalLines, userId);
        }

        protected async Task<Voucher?> AutoPostVoucherAsync(string type, string reference, string narration, List<(string AccCode, decimal Debit, decimal Credit)> lines, int userId)
        {
            if (lines == null || !lines.Any()) return null;

            var totalDebit = lines.Sum(x => x.Debit);
            var totalCredit = lines.Sum(x => x.Credit);

            // Fetch current count for voucher number
            var count = (await _unitOfWork.Vouchers.FindAsync(v => v.VoucherType == type)).Count() + 1;
            var voucherNumber = $"{type}-{DateTime.Now:yyyyMM}-{count:D4}";

            var voucher = new Voucher
            {
                VoucherType = type,
                VoucherNumber = voucherNumber,
                VoucherDate = DateOnly.FromDateTime(DateTime.Today),
                Reference = reference,
                Narration = narration,
                TotalDebit = totalDebit,
                TotalCredit = totalCredit,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                // System-generated vouchers are always approved immediately — no manual approval needed
                Source = "System",
                Status = "Approved"
            };

            await _unitOfWork.Vouchers.AddAsync(voucher);
            await _unitOfWork.SaveChangesAsync(); // Get ID

            int sortOrder = 1;
            foreach (var line in lines.Where(l => l.Debit > 0 || l.Credit > 0))
            {
                var account = (await _unitOfWork.ChartOfAccounts.FindAsync(a => a.AccountCode == line.AccCode)).FirstOrDefault();
                if (account == null)
                {
                    throw new System.Exception($"Accounting error: Account code '{line.AccCode}' not found in Chart of Accounts.");
                }

                var vLine = new VoucherLine
                {
                    VoucherId = voucher.VoucherId,
                    AccountId = account.AccountId,
                    Description = narration,
                    Debit = line.Debit,
                    Credit = line.Credit,
                    SortOrder = sortOrder++
                };
                await _unitOfWork.VoucherLines.AddAsync(vLine);

                // System vouchers always post directly to GeneralLedger
                await _unitOfWork.GeneralLedgers.AddAsync(new GeneralLedger
                {
                    AccountId = account.AccountId,
                    TransactionDate = voucher.VoucherDate.ToDateTime(TimeOnly.MinValue),
                    TransactionType = "Voucher",
                    ReferenceNumber = voucher.VoucherNumber,
                    Debit = line.Debit,
                    Credit = line.Credit,
                    Description = narration,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                });

                // Update sub-ledger
                await PostToSubLedgerAsync(reference, account, line.Debit, line.Credit, narration, userId);
            }

            await _unitOfWork.SaveChangesAsync();
            return voucher;
        }

        /// <summary>
        /// Posts to the sub-ledger (AccountLedgers table) for customer/supplier entries.
        /// </summary>
        protected async Task PostToSubLedgerAsync(string reference, ChartOfAccount account, decimal debit, decimal credit, string? narration, int userId)
        {
            string? accountNumber = null;
            Company? company = null;
            Shop? shop = null;

            string cleanRef = reference ?? "";
            string? subLedgerAccount = null;
            if (cleanRef.Contains(":"))
            {
                var parts = cleanRef.Split(':');
                cleanRef = parts[0];
                subLedgerAccount = parts[1];
            }

            if (cleanRef.EndsWith("-REV", StringComparison.OrdinalIgnoreCase))
                cleanRef = cleanRef.Substring(0, cleanRef.Length - 4);

            // 1. Try to find customer/supplier/expense by transaction reference
            if (!string.IsNullOrEmpty(cleanRef))
            {
                if (cleanRef.StartsWith("EXP-", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(subLedgerAccount))
                {
                    var expenseAccCode = await GetAccountCodeFromSetupAsync("Expense", "EXP-MIS-001");
                    if (account.AccountCode == expenseAccCode || account.AccountType == "Expense" || account.AccountType == "Expenses" || account.AccountCode.StartsWith("EXP-"))
                    {
                        accountNumber = subLedgerAccount;
                        company = (await _unitOfWork.Companies.GetAllAsync()).FirstOrDefault();
                        shop = (await _unitOfWork.Shops.GetAllAsync()).FirstOrDefault();
                    }
                }
                else if (cleanRef.StartsWith("SALE-", StringComparison.OrdinalIgnoreCase))
                {
                    // Check if this account is Receivable or Parties
                    var receivableAcc = await GetAccountCodeFromSetupAsync("Receivable", "CU-001");
                    if (account.AccountCode == receivableAcc || account.AccountType == "Parties")
                    {
                        var sale = (await _unitOfWork.Sales.FindAsync(s => s.SaleNumber == cleanRef)).FirstOrDefault();
                        if (sale != null && sale.CustomerId.HasValue)
                        {
                            var customer = await _unitOfWork.Customers.GetByIdAsync(sale.CustomerId.Value);
                            if (customer != null && !string.IsNullOrEmpty(customer.CustomerCode))
                            {
                                accountNumber = "AR-C-" + customer.CustomerCode;
                                company = (await _unitOfWork.Companies.GetAllAsync()).FirstOrDefault(c => c.CompanyId == sale.CompanyId);
                                shop = (await _unitOfWork.Shops.GetAllAsync()).FirstOrDefault(s => s.ShopId == sale.ShopId);
                            }
                        }
                    }
                }
                else if (cleanRef.StartsWith("PINV-", StringComparison.OrdinalIgnoreCase))
                {
                    // Check if this account is Payable/Supplier
                    var payableAcc = await GetAccountCodeFromSetupAsync("Payable", "LIA-AP-001");
                    var supplier = (await _unitOfWork.Suppliers.FindAsync(s => s.AccountId == account.AccountId)).FirstOrDefault();
                    
                    if (account.AccountCode == payableAcc || account.AccountCode.StartsWith("AP-S-") || account.AccountType == "Liabilities" || account.AccountType == "Liablilities" || supplier != null)
                    {
                        var pinv = (await _unitOfWork.PurchaseInvoices.FindAsync(pi => pi.InvoiceNumber == cleanRef)).FirstOrDefault();
                        if (pinv != null)
                        {
                            if (supplier == null)
                            {
                                supplier = await _unitOfWork.Suppliers.GetByIdAsync(pinv.SupplierId);
                            }
                            if (supplier != null && !string.IsNullOrEmpty(supplier.SupplierCode))
                            {
                                accountNumber = "AP-S-" + supplier.SupplierCode;
                                company = (await _unitOfWork.Companies.GetAllAsync()).FirstOrDefault(c => c.CompanyId == pinv.CompanyId);
                                shop = (await _unitOfWork.Shops.GetAllAsync()).FirstOrDefault(s => s.ShopId == pinv.ShopId);
                            }
                        }
                    }
                }
            }

            // 2. If not found by reference, check if the accountId is mapped directly to a Supplier (e.g. for manual vouchers)
            if (string.IsNullOrEmpty(accountNumber))
            {
                var supplier = (await _unitOfWork.Suppliers.FindAsync(s => s.AccountId == account.AccountId)).FirstOrDefault();
                if (supplier != null && !string.IsNullOrEmpty(supplier.SupplierCode))
                {
                    accountNumber = "AP-S-" + supplier.SupplierCode;
                    company = (await _unitOfWork.Companies.GetAllAsync()).FirstOrDefault(c => c.CompanyId == supplier.CompanyId);
                    shop = (await _unitOfWork.Shops.GetAllAsync()).FirstOrDefault(s => s.ShopId == supplier.ShopId);
                }
            }

            // 3. Post if we resolved an accountNumber
            if (!string.IsNullOrEmpty(accountNumber))
            {
                await _unitOfWork.AccountLedgers.AddAsync(new AccountLedger
                {
                    AccountNumber = accountNumber,
                    TransactionDate = DateTime.UtcNow,
                    ReferenceNumber = cleanRef,
                    Description = narration,
                    Debit = debit,
                    Credit = credit,
                    Balance = 0,
                    CreatedAt = DateTime.UtcNow,
                    CompanyId = company?.CompanyId ?? 1,
                    ShopId = shop?.ShopId ?? 1
                });
            }
        }
    }
}
