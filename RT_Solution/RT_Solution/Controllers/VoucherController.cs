using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RT_Solution.Controllers
{
    public class VoucherController : BaseController
    {
        private readonly IUnitOfWork _uow;
        // Voucher type display names and prefixes
        private static readonly Dictionary<string, (string Label, string Prefix, string Icon, string Color)> VoucherTypes = new()
        {
            ["JV"]  = ("Journal Voucher",       "JV",  "fa-book",          "#6366f1"),
            ["BPV"] = ("Bank Payment Voucher",  "BPV", "fa-university",    "#ef4444"),
            ["BRV"] = ("Bank Receipt Voucher",  "BRV", "fa-piggy-bank",    "#10b981"),
            ["CPV"] = ("Cash Payment Voucher",  "CPV", "fa-money-bill",    "#f59e0b"),
            ["CRV"] = ("Cash Receipt Voucher",  "CRV", "fa-hand-holding-usd", "#3b82f6"),
        };

        public VoucherController(IUnitOfWork uow) : base(uow) { _uow = uow; }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.VoucherTypes = VoucherTypes;
            var vouchers = (await _uow.Vouchers.GetAllAsync())
                .OrderByDescending(v => v.VoucherDate)
                .ToList();
            return View(vouchers);
        }

        [HttpGet]
        public async Task<IActionResult> Form(int? id, string type = "JV")
        {
            ViewBag.VoucherTypes = VoucherTypes;
            ViewBag.Accounts = (await _uow.ChartOfAccounts.GetAllAsync())
                .Where(a => a.IsActive)
                .OrderBy(a => a.AccountCode)
                .ToList();

            if (id.HasValue && id > 0)
            {
                var existing = (await _uow.Vouchers.FindAsync(v => v.VoucherId == id.Value)).FirstOrDefault();
                if (existing == null) return NotFound();
                existing.VoucherLines = (await _uow.VoucherLines.FindAsync(l => l.VoucherId == id.Value))
                    .OrderBy(l => l.SortOrder).ToList();
                return View(existing);
            }

            var prefix = VoucherTypes.ContainsKey(type) ? VoucherTypes[type].Prefix : "JV";
            var count = (await _uow.Vouchers.FindAsync(v => v.VoucherType == type)).Count() + 1;

            var model = new Voucher
            {
                VoucherType = type,
                VoucherDate = DateOnly.FromDateTime(DateTime.Today),
                Status = "Draft",
                VoucherNumber = $"{prefix}-{DateTime.Now:yyyyMM}-{count:D4}",
                VoucherLines = new List<VoucherLine>
                {
                    new VoucherLine { SortOrder = 1 },
                    new VoucherLine { SortOrder = 2 }
                }
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] VoucherSaveDto dto)
        {
            if (dto.Lines == null || !dto.Lines.Any())
                return Json(new { success = false, message = "Please add at least one line." });

            var totalDebit  = dto.Lines.Sum(l => l.Debit);
            var totalCredit = dto.Lines.Sum(l => l.Credit);

            if (dto.PostVoucher && Math.Abs(totalDebit - totalCredit) > 0.001m)
                return Json(new { success = false, message = $"Voucher is not balanced. Debit: {totalDebit:N2} | Credit: {totalCredit:N2}" });

            try
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                if (dto.VoucherId > 0)
                {
                    // Update existing manual voucher
                    var voucher = (await _uow.Vouchers.FindAsync(v => v.VoucherId == dto.VoucherId)).FirstOrDefault();
                    if (voucher == null) return Json(new { success = false, message = "Voucher not found." });
                    if (voucher.Status == "Approved") return Json(new { success = false, message = "Cannot edit an approved voucher." });

                    voucher.VoucherDate = DateOnly.FromDateTime(dto.VoucherDate);
                    voucher.Reference   = dto.Reference;
                    voucher.Narration   = dto.Narration;
                    voucher.TotalDebit  = totalDebit;
                    voucher.TotalCredit = totalCredit;
                    voucher.Source      = "Manual";
                    // Manual vouchers: Draft → Pending (awaiting explicit approval). Never auto-approve.
                    voucher.Status = dto.PostVoucher ? "Pending" : "Draft";
                    _uow.Vouchers.Update(voucher);

                    var oldLines = await _uow.VoucherLines.FindAsync(l => l.VoucherId == dto.VoucherId);
                    _uow.VoucherLines.RemoveRange(oldLines);

                    int s = 1;
                    foreach (var l in dto.Lines)
                        await _uow.VoucherLines.AddAsync(new VoucherLine { VoucherId = dto.VoucherId, AccountId = l.AccountId, Description = l.Description, Debit = l.Debit, Credit = l.Credit, SortOrder = s++ });
                }
                else
                {
                    var voucher = new Voucher
                    {
                        VoucherType   = dto.VoucherType,
                        VoucherNumber = dto.VoucherNumber,
                        VoucherDate   = DateOnly.FromDateTime(dto.VoucherDate),
                        Reference     = dto.Reference,
                        Narration     = dto.Narration,
                        TotalDebit    = totalDebit,
                        TotalCredit   = totalCredit,
                        // Manual vouchers: Draft → Pending (awaiting explicit approval). Never auto-approve.
                        Source        = "Manual",
                        Status        = dto.PostVoucher ? "Pending" : "Draft",
                        CreatedBy     = userId,
                        CreatedAt     = DateTime.UtcNow
                    };
                    await _uow.Vouchers.AddAsync(voucher);
                    await _uow.SaveChangesAsync();

                    int s = 1;
                    foreach (var l in dto.Lines)
                        await _uow.VoucherLines.AddAsync(new VoucherLine { VoucherId = voucher.VoucherId, AccountId = l.AccountId, Description = l.Description, Debit = l.Debit, Credit = l.Credit, SortOrder = s++ });
                }

                await _uow.SaveChangesAsync();
                string statusMsg = dto.PostVoucher
                    ? "Voucher submitted for approval. An authoriser must approve it before it posts to the ledger."
                    : "Voucher saved as draft.";
                return Json(new { success = true, message = statusMsg });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private async Task PostToLedgerInternal(int voucherId, int userId)
        {
            var voucher = (await _uow.Vouchers.FindAsync(v => v.VoucherId == voucherId)).FirstOrDefault();
            if (voucher == null) return;

            var lines = (await _uow.VoucherLines.FindAsync(l => l.VoucherId == voucherId)).ToList();
            foreach (var l in lines.Where(x => x.Debit > 0 || x.Credit > 0))
            {
                var account = (await _uow.ChartOfAccounts.FindAsync(a => a.AccountId == l.AccountId)).FirstOrDefault();
                if (account == null) continue;

                await _uow.GeneralLedgers.AddAsync(new GeneralLedger
                {
                    AccountId       = l.AccountId,
                    TransactionDate = voucher.VoucherDate.ToDateTime(TimeOnly.MinValue),
                    TransactionType = "Voucher",
                    ReferenceNumber = voucher.VoucherNumber,
                    Debit           = l.Debit,
                    Credit          = l.Credit,
                    Description     = l.Description ?? voucher.Narration,
                    CreatedBy       = userId,
                    CreatedAt       = DateTime.UtcNow
                });

                // Write to sub-ledger if applicable
                await PostToSubLedgerAsync(voucher.Reference ?? voucher.VoucherNumber, account, l.Debit, l.Credit, l.Description ?? voucher.Narration, userId);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var v = (await _uow.Vouchers.FindAsync(x => x.VoucherId == id)).FirstOrDefault();
            if (v == null) return Json(new { success = false, message = "Not found." });
            if (v.Status == "Approved") return Json(new { success = false, message = "Approved vouchers cannot be deleted." });
            _uow.Vouchers.Remove(v);
            await _uow.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var voucher = (await _uow.Vouchers.FindAsync(v => v.VoucherId == id)).FirstOrDefault();
                if (voucher == null) return Json(new { success = false, message = "Voucher not found." });

                // Only manual vouchers go through approval. System vouchers are already Approved.
                if (voucher.Source == "System")
                    return Json(new { success = false, message = "System-generated vouchers are approved automatically and cannot be re-approved." });

                if (voucher.Status != "Pending")
                    return Json(new { success = false, message = "Only vouchers with Pending status can be approved." });

                if (Math.Abs(voucher.TotalDebit - voucher.TotalCredit) > 0.001m)
                    return Json(new { success = false, message = "Voucher is not balanced." });

                int userId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");

                voucher.Status = "Approved";
                _uow.Vouchers.Update(voucher);

                // Post to Ledger only upon explicit approval of a manual voucher
                await PostToLedgerInternal(id, userId);

                await _uow.SaveChangesAsync();
                return Json(new { success = true, message = "Voucher approved and posted to ledger." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ApproveAll(string? type)
        {
            try
            {
                var query = await _uow.Vouchers.FindAsync(v => v.Status == "Pending");
                var pendingVouchers = query.ToList();

                if (!string.IsNullOrEmpty(type))
                {
                    pendingVouchers = pendingVouchers.Where(v => v.VoucherType == type).ToList();
                }

                if (!pendingVouchers.Any())
                    return Json(new { success = false, message = "No pending vouchers found to approve." });

                int userId = int.Parse(HttpContext.Session.GetString("UserId") ?? "1");
                int approvedCount = 0;

                foreach (var voucher in pendingVouchers)
                {
                    if (voucher.Source == "System")
                        continue;

                    if (Math.Abs(voucher.TotalDebit - voucher.TotalCredit) > 0.001m)
                        continue;

                    voucher.Status = "Approved";
                    _uow.Vouchers.Update(voucher);
                    await PostToLedgerInternal(voucher.VoucherId, userId);
                    approvedCount++;
                }

                if (approvedCount > 0)
                {
                    await _uow.SaveChangesAsync();
                    return Json(new { success = true, message = $"Successfully approved {approvedCount} voucher(s) and posted to ledger." });
                }
                else
                {
                    return Json(new { success = false, message = "No balanced pending vouchers could be approved." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAccounts()
        {
            var accounts = (await _uow.ChartOfAccounts.GetAllAsync())
                .Where(a => a.IsActive)
                .OrderBy(a => a.AccountCode)
                .Select(a => new { a.AccountId, a.AccountCode, a.AccountName, a.AccountType });
            return Json(accounts);
        }
    }

    // DTOs
    public class VoucherSaveDto
    {
        public int VoucherId { get; set; }
        public string VoucherType { get; set; } = "JV";
        public string VoucherNumber { get; set; } = "";
        public DateTime VoucherDate { get; set; }
        public string? Reference { get; set; }
        public string? Narration { get; set; }
        public bool PostVoucher { get; set; }
        public List<VoucherLineDto> Lines { get; set; } = new();
    }

    public class VoucherLineDto
    {
        public int AccountId { get; set; }
        public string? Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
