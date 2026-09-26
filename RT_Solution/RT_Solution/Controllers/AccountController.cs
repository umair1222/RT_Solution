using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RT_Solution.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public AccountController(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAccounts()
        {
            var allAccounts = (await _unitOfWork.ChartOfAccounts.GetAllAsync())
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.AccountCode)
                .ToList();

            var tree = BuildTree(allAccounts, null);
            return Json(tree);
        }

        private List<object> BuildTree(List<ChartOfAccount> source, string? parentCode)
        {
            return source
                .Where(x => x.ParentAccountNo == parentCode)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.AccountCode)
                .Select(x => new
                {
                    id = x.AccountId,
                    code = x.AccountCode,
                    name = x.AccountName,
                    type = x.AccountType,
                    parentCode = x.ParentAccountNo,
                    openingBalance = x.OpeningBalance ?? 0,
                    currentBalance = x.CurrentBalance ?? 0,
                    isActive = x.IsActive,
                    sortOrder = x.SortOrder,
                    children = BuildTree(source, x.AccountCode)
                })
                .Cast<object>()
                .ToList();
        }

        [HttpPost]
        public async Task<IActionResult> UpsertAccount([FromBody] ChartOfAccount model)
        {
            if (string.IsNullOrEmpty(model.AccountCode) || string.IsNullOrEmpty(model.AccountName))
                return Json(new { success = false, message = "Account Code and Name are required." });

            try
            {
                if (model.AccountId > 0)
                {
                    var existing = await _unitOfWork.ChartOfAccounts.GetByIdAsync(model.AccountId);
                    if (existing == null) return Json(new { success = false, message = "Account not found." });

                    existing.AccountName = model.AccountName;
                    existing.AccountCode = model.AccountCode;
                    existing.AccountType = model.AccountType;
                    existing.ParentAccountNo = model.ParentAccountNo;
                    existing.OpeningBalance = model.OpeningBalance;
                    existing.IsActive = model.IsActive;
                    existing.SortOrder = model.SortOrder;

                    _unitOfWork.ChartOfAccounts.Update(existing);
                }
                else
                {
                    // Auto-assign sort order if not specified
                    if (model.SortOrder == 0)
                    {
                        var siblings = await _unitOfWork.ChartOfAccounts.FindAsync(x => x.ParentAccountNo == model.ParentAccountNo);
                        model.SortOrder = siblings.Any() ? siblings.Max(s => s.SortOrder) + 10 : 10;
                    }
                    model.CreatedAt = DateTime.UtcNow;
                    model.CurrentBalance = model.OpeningBalance ?? 0;
                    await _unitOfWork.ChartOfAccounts.AddAsync(model);
                }

                await _unitOfWork.SaveChangesAsync();
                return Json(new { success = true, message = "Account saved successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ReorderAccounts([FromBody] List<ReorderItem> items)
        {
            try
            {
                foreach (var item in items)
                {
                    var account = await _unitOfWork.ChartOfAccounts.GetByIdAsync(item.Id);
                    if (account != null)
                    {
                        account.SortOrder = item.SortOrder;
                        _unitOfWork.ChartOfAccounts.Update(account);
                    }
                }
                await _unitOfWork.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAccount(int id)
        {
            try
            {
                var account = await _unitOfWork.ChartOfAccounts.GetByIdAsync(id);
                if (account == null) return Json(new { success = false, message = "Account not found." });

                var hasChildren = (await _unitOfWork.ChartOfAccounts.FindAsync(x => x.ParentAccountNo == account.AccountCode)).Any();
                if (hasChildren) return Json(new { success = false, message = "Cannot delete: this account has sub-accounts." });

                _unitOfWork.ChartOfAccounts.Remove(account);
                await _unitOfWork.SaveChangesAsync();
                return Json(new { success = true, message = "Account deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Setup()
        {
            var activeAccounts = (await _unitOfWork.ChartOfAccounts.FindAsync(a => a.IsActive == true))
                .OrderBy(a => a.AccountName)
                .ToList();
            ViewBag.Accounts = activeAccounts;

            var setups = (await _unitOfWork.AccountSetups.GetAllAsync()).ToList();

            var defaultKeys = new[] { "Inventory", "Sales", "SalesReturn", "Receivable", "COGS", "Payable", "Expense", "Cash", "Bank" };
            bool checkSave = false;
            foreach (var key in defaultKeys)
            {
                if (!setups.Any(s => s.AccountKey == key))
                {
                    int defaultAccId = activeAccounts.FirstOrDefault()?.AccountId ?? 1;
                    if (key == "Sales")       defaultAccId = activeAccounts.FirstOrDefault(a => a.AccountCode == "INC-SAL-001")?.AccountId ?? (activeAccounts.Count > 1 ? activeAccounts[1].AccountId : defaultAccId);
                    if (key == "SalesReturn") defaultAccId = activeAccounts.FirstOrDefault(a => a.AccountCode == "EXP-SR-001")?.AccountId ?? (activeAccounts.Count > 2 ? activeAccounts[2].AccountId : defaultAccId);
                    if (key == "Receivable")  defaultAccId = activeAccounts.FirstOrDefault(a => a.AccountCode == "CU-001")?.AccountId ?? (activeAccounts.Count > 5 ? activeAccounts[5].AccountId : defaultAccId);
                    if (key == "COGS")        defaultAccId = activeAccounts.FirstOrDefault(a => a.AccountCode == "EXP-COG-001")?.AccountId ?? defaultAccId;
                    if (key == "Payable")     defaultAccId = activeAccounts.FirstOrDefault(a => a.AccountCode == "LIA-AP-001")?.AccountId ?? defaultAccId;
                    if (key == "Expense")     defaultAccId = activeAccounts.FirstOrDefault(a => a.AccountCode == "EXP-MIS-001")?.AccountId ?? activeAccounts.FirstOrDefault(a => a.AccountType == "Expense" || a.AccountType == "Expenses")?.AccountId ?? defaultAccId;
                    if (key == "Cash")        defaultAccId = activeAccounts.FirstOrDefault(a => a.AccountCode == "AST-CSH-001")?.AccountId ?? defaultAccId;
                    if (key == "Bank")        defaultAccId = activeAccounts.FirstOrDefault(a => a.AccountCode == "AST-BNK-001")?.AccountId ?? defaultAccId;

                    var newSetup = new AccountSetup
                    {
                        AccountKey = key,
                        AccountId = defaultAccId
                    };
                    await _unitOfWork.AccountSetups.AddAsync(newSetup);
                    setups.Add(newSetup);
                    checkSave = true;
                }
            }
            if (checkSave)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return View(setups);
        }

        [HttpPost]
        public async Task<IActionResult> SaveSetup(Dictionary<string, int> mappings)
        {
            if (mappings != null)
            {
                foreach (var mapping in mappings)
                {
                    var key = mapping.Key;
                    var accountId = mapping.Value;

                    var setup = (await _unitOfWork.AccountSetups.FindAsync(s => s.AccountKey == key)).FirstOrDefault();
                    if (setup != null)
                    {
                        setup.AccountId = accountId;
                        _unitOfWork.AccountSetups.Update(setup);
                    }
                    else
                    {
                        await _unitOfWork.AccountSetups.AddAsync(new AccountSetup
                        {
                            AccountKey = key,
                            AccountId = accountId
                        });
                    }
                }
                await _unitOfWork.SaveChangesAsync();
                TempData["SuccessMessage"] = "Account setup updated successfully.";
            }
            return RedirectToAction(nameof(Setup));
        }
    }

    public class ReorderItem
    {
        public int Id { get; set; }
        public int SortOrder { get; set; }
    }
}
