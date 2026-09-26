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
    public class AccountReportsController : BaseController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountReportsController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment) : base(unitOfWork)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAccounts()
        {
            var accounts = await _unitOfWork.ChartOfAccounts.GetAllAsync();
            var list = accounts
                .Where(a => a.IsActive)
                .OrderBy(a => a.AccountCode)
                .Select(a => new { a.AccountId, a.AccountCode, a.AccountName })
                .ToList();
            return Json(list);
        }

        [HttpGet]
        public async Task<IActionResult> GetAccountLedgerNumbers()
        {
            var ledgers = await _unitOfWork.AccountLedgers.GetAllAsync();
            var accountNumbers = ledgers
                .Where(l => !string.IsNullOrEmpty(l.AccountNumber))
                .Select(l => l.AccountNumber)
                .Distinct()
                .ToList();

            var suppliers = await _unitOfWork.Suppliers.GetAllAsync();
            var customers = await _unitOfWork.Customers.GetAllAsync();
            var accounts = await _unitOfWork.ChartOfAccounts.GetAllAsync();

            var list = new List<object>();
            foreach (var num in accountNumbers.OrderBy(n => n))
            {
                string displayName = num;
                if (num.StartsWith("AP-S-"))
                {
                    var code = num.Substring(5);
                    var supplier = suppliers.FirstOrDefault(s => s.SupplierCode == code);
                    if (supplier != null)
                    {
                        displayName = $"{num} - {supplier.SupplierName} (Supplier)";
                    }
                }
                else if (num.StartsWith("AR-C-"))
                {
                    var code = num.Substring(5);
                    var customer = customers.FirstOrDefault(c => c.CustomerCode == code);
                    if (customer != null)
                    {
                        displayName = $"{num} - {customer.CustomerName} (Customer)";
                    }
                }
                else
                {
                    var account = accounts.FirstOrDefault(a => a.AccountCode == num);
                    if (account != null)
                    {
                        displayName = $"{num} - {account.AccountName} ({account.AccountType})";
                    }
                }
                
                list.Add(new { AccountNumber = num, DisplayName = displayName });
            }

            return Json(list);
        }

        [HttpGet]
        public async Task<IActionResult> GetVoucherTypes()
        {
            var vouchers = await _unitOfWork.Vouchers.GetAllAsync();
            var types = vouchers
                .Select(v => v.VoucherType)
                .Distinct()
                .OrderBy(t => t)
                .ToList();
            return Json(types);
        }

        [HttpGet]
        public async Task<IActionResult> GetReport(string reportType, string? startDate, string? endDate, int? accountId, string? targetDate)
        {
            try
            {
                // Parse dates
                DateTime start = string.IsNullOrEmpty(startDate) ? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1) : DateTime.Parse(startDate);
                DateTime end = string.IsNullOrEmpty(endDate) ? DateTime.Today.AddHours(23).AddMinutes(59).AddSeconds(59) : DateTime.Parse(endDate).AddHours(23).AddMinutes(59).AddSeconds(59);
                DateTime target = string.IsNullOrEmpty(targetDate) ? DateTime.Today.AddHours(23).AddMinutes(59).AddSeconds(59) : DateTime.Parse(targetDate).AddHours(23).AddMinutes(59).AddSeconds(59);

                LocalReport localReport = new LocalReport();
                string rdlcPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Reports", $"{reportType}.rdlc");
                
                if (!System.IO.File.Exists(rdlcPath))
                {
                    return NotFound($"Report definition file not found: {reportType}.rdlc");
                }
                
                localReport.ReportPath = rdlcPath;
                localReport.EnableExternalImages = true;

                if (reportType == "TrialBalance")
                {
                    var data = await GenerateTrialBalanceData(start, end);
                    localReport.DataSources.Add(new ReportDataSource("TrialBalanceDS", data));
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("Period", $"Period: {start:dd/MM/yyyy} To {end:dd/MM/yyyy}"),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else if (reportType == "Ledger")
                {
                    if (!accountId.HasValue || accountId == 0)
                    {
                        return BadRequest("Account must be selected.");
                    }
                    var account = await _unitOfWork.ChartOfAccounts.GetByIdAsync(accountId.Value);
                    if (account == null) return NotFound("Account not found");

                    var data = await GenerateLedgerData(accountId.Value, start, end);
                    localReport.DataSources.Add(new ReportDataSource("LedgerDS", data));
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("AccountName", $"{account.AccountCode} - {account.AccountName}"),
                        new ReportParameter("Period", $"Period: {start:dd/MM/yyyy} To {end:dd/MM/yyyy}"),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else if (reportType == "ProfitLoss")
                {
                    var data = await GenerateProfitLossData(start, end);
                    localReport.DataSources.Add(new ReportDataSource("ProfitLossDS", data));

                    // Calculate totals for parameters
                    decimal totalIncome = data.Where(d => d.GroupName == "Income").Sum(d => d.Amount);
                    decimal totalExpense = data.Where(d => d.GroupName == "Expense").Sum(d => d.Amount);
                    decimal netProfit = totalIncome - totalExpense;

                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("Period", $"Period: {start:dd/MM/yyyy} To {end:dd/MM/yyyy}"),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
                        new ReportParameter("TotalIncome", totalIncome.ToString("N2")),
                        new ReportParameter("TotalExpense", totalExpense.ToString("N2")),
                        new ReportParameter("NetProfit", netProfit.ToString("N2"))
                    });
                }
                else if (reportType == "BalanceSheet")
                {
                    var data = await GenerateBalanceSheetData(target);
                    localReport.DataSources.Add(new ReportDataSource("BalanceSheetDS", data));

                    // Calculate totals for parameters
                    decimal totalAssets = data.Where(d => d.GroupName == "Assets").Sum(d => d.Amount);
                    decimal totalLiabilities = data.Where(d => d.GroupName == "Liabilities").Sum(d => d.Amount);
                    decimal totalEquity = data.Where(d => d.GroupName == "Equity").Sum(d => d.Amount);
                    decimal totalLiabEquity = totalLiabilities + totalEquity;

                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("AsOfDate", $"As of Date: {target:dd/MM/yyyy}"),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
                        new ReportParameter("TotalAssets", totalAssets.ToString("N2")),
                        new ReportParameter("TotalLiabilities", totalLiabilities.ToString("N2")),
                        new ReportParameter("TotalEquity", totalEquity.ToString("N2")),
                        new ReportParameter("TotalLiabilitiesEquity", totalLiabEquity.ToString("N2"))
                    });
                }
                else if (reportType == "VoucherRegister")
                {
                    string? typeFilter = HttpContext.Request.Query["vType"];
                    string? statusFilter = HttpContext.Request.Query["status"];

                    var data = await GenerateVoucherRegisterData(start, end, typeFilter, statusFilter);
                    localReport.DataSources.Add(new ReportDataSource("VoucherDS", data));
                    
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("Period", $"Period: {start:dd/MM/yyyy} To {end:dd/MM/yyyy}"),
                        new ReportParameter("VoucherTypeFilter", string.IsNullOrEmpty(typeFilter) ? "All" : typeFilter),
                        new ReportParameter("StatusFilter", string.IsNullOrEmpty(statusFilter) ? "All" : statusFilter),
                        new ReportParameter("PrintDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    });
                }
                else if (reportType == "AccountLedger")
                {
                    string? accountNumber = HttpContext.Request.Query["accountNumber"];
                    if (string.IsNullOrEmpty(accountNumber))
                    {
                        return BadRequest("Account Number must be provided.");
                    }

                    var data = await GenerateAccountLedgerData(accountNumber, start, end);
                    localReport.DataSources.Add(new ReportDataSource("LedgerDS", data));
                    localReport.SetParameters(new ReportParameter[] {
                        new ReportParameter("AccountName", $"Account Number: {accountNumber}"),
                        new ReportParameter("Period", $"Period: {start:dd/MM/yyyy} To {end:dd/MM/yyyy}"),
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

        private async Task<List<TrialBalanceReportModel>> GenerateTrialBalanceData(DateTime startDate, DateTime endDate)
        {
            var accounts = (await _unitOfWork.ChartOfAccounts.GetAllAsync()).Where(a => a.IsActive).ToList();
            var glEntries = await _unitOfWork.GeneralLedgers.GetAllAsync();

            var result = new List<TrialBalanceReportModel>();

            foreach (var account in accounts)
            {
                // 1. Calculate opening balance (prior to startDate)
                var priorEntries = glEntries.Where(x => x.AccountId == account.AccountId && x.TransactionDate < startDate).ToList();
                decimal priorDebit = priorEntries.Sum(x => x.Debit ?? 0);
                decimal priorCredit = priorEntries.Sum(x => x.Credit ?? 0);

                decimal baseOpening = account.OpeningBalance ?? 0;
                decimal openingDebit = 0;
                decimal openingCredit = 0;

                bool isDebitNormal = account.AccountType == "Asset" || account.AccountType == "Expense" || account.AccountType == "Parties";

                if (isDebitNormal)
                {
                    decimal bal = baseOpening + priorDebit - priorCredit;
                    if (bal >= 0) openingDebit = bal;
                    else openingCredit = -bal;
                }
                else
                {
                    decimal bal = baseOpening + priorCredit - priorDebit;
                    if (bal >= 0) openingCredit = bal;
                    else openingDebit = -bal;
                }

                // 2. Calculate period transactions
                var periodEntries = glEntries.Where(x => x.AccountId == account.AccountId && x.TransactionDate >= startDate && x.TransactionDate <= endDate).ToList();
                decimal periodDebit = periodEntries.Sum(x => x.Debit ?? 0);
                decimal periodCredit = periodEntries.Sum(x => x.Credit ?? 0);

                // 3. Calculate closing balance
                decimal closingDebit = 0;
                decimal closingCredit = 0;

                if (isDebitNormal)
                {
                    decimal bal = (openingDebit - openingCredit) + periodDebit - periodCredit;
                    if (bal >= 0) closingDebit = bal;
                    else closingCredit = -bal;
                }
                else
                {
                    decimal bal = (openingCredit - openingDebit) + periodCredit - periodDebit;
                    if (bal >= 0) closingCredit = bal;
                    else closingDebit = -bal;
                }

                // Only include if there is any activity or non-zero balance
                if (openingDebit != 0 || openingCredit != 0 || periodDebit != 0 || periodCredit != 0 || closingDebit != 0 || closingCredit != 0)
                {
                    result.Add(new TrialBalanceReportModel
                    {
                        AccountCode = account.AccountCode,
                        AccountName = account.AccountName,
                        AccountType = account.AccountType,
                        ClosingDebit = closingDebit,
                        ClosingCredit = closingCredit
                    });
                }
            }

            return result.OrderBy(r => r.AccountCode).ToList();
        }

        private async Task<List<LedgerReportModel>> GenerateLedgerData(int accountId, DateTime startDate, DateTime endDate)
        {
            var account = await _unitOfWork.ChartOfAccounts.GetByIdAsync(accountId);
            if (account == null) return new List<LedgerReportModel>();

            var glEntries = await _unitOfWork.GeneralLedgers.FindAsync(x => x.AccountId == accountId);

            // Calculate opening balance before startDate
            var priorEntries = glEntries.Where(x => x.TransactionDate < startDate).ToList();
            decimal priorDebit = priorEntries.Sum(x => x.Debit ?? 0);
            decimal priorCredit = priorEntries.Sum(x => x.Credit ?? 0);

            decimal baseOpening = account.OpeningBalance ?? 0;
            bool isDebitNormal = account.AccountType == "Asset" || account.AccountType == "Expense" || account.AccountType == "Parties";

            decimal runningBalance = 0;
            if (isDebitNormal)
            {
                runningBalance = baseOpening + priorDebit - priorCredit;
            }
            else
            {
                runningBalance = baseOpening + priorCredit - priorDebit;
            }

            var result = new List<LedgerReportModel>();

            // Add opening balance line
            result.Add(new LedgerReportModel
            {
                TransactionDate = startDate.ToString("dd/MM/yyyy"),
                TransactionType = "System",
                ReferenceNumber = "OB",
                Description = "Opening Balance",
                Debit = 0,
                Credit = 0,
                Balance = runningBalance
            });

            // Filter and sort period entries
            var periodEntries = glEntries
                .Where(x => x.TransactionDate >= startDate && x.TransactionDate <= endDate)
                .OrderBy(x => x.TransactionDate)
                .ThenBy(x => x.LedgerId)
                .ToList();

            foreach (var entry in periodEntries)
            {
                decimal debit = entry.Debit ?? 0;
                decimal credit = entry.Credit ?? 0;

                if (isDebitNormal)
                {
                    runningBalance += debit - credit;
                }
                else
                {
                    runningBalance += credit - debit;
                }

                result.Add(new LedgerReportModel
                {
                    TransactionDate = entry.TransactionDate.ToString("dd/MM/yyyy"),
                    TransactionType = entry.TransactionType ?? "-",
                    ReferenceNumber = entry.ReferenceNumber ?? "-",
                    Description = entry.Description ?? "-",
                    Debit = debit,
                    Credit = credit,
                    Balance = runningBalance
                });
            }

            return result;
        }

        private async Task<List<LedgerReportModel>> GenerateAccountLedgerData(string accountNumber, DateTime startDate, DateTime endDate)
        {
            var glEntries = await _unitOfWork.AccountLedgers.FindAsync(x => x.AccountNumber == accountNumber);

            // Determine normal balance side: AP-S- (Accounts Payable / Supplier) = credit-normal
            // AR-C- (Accounts Receivable / Customer) = debit-normal
            bool isCreditNormal = accountNumber.StartsWith("AP-S-", StringComparison.OrdinalIgnoreCase);

            // Calculate opening balance before startDate
            var priorEntries = glEntries.Where(x => x.TransactionDate < startDate).ToList();
            decimal priorDebit = priorEntries.Sum(x => x.Debit);
            decimal priorCredit = priorEntries.Sum(x => x.Credit);

            // Correct sign: credit-normal accounts (AP) show credit balance as positive
            decimal runningBalance = isCreditNormal
                ? priorCredit - priorDebit
                : priorDebit - priorCredit;

            var result = new List<LedgerReportModel>();

            // Add opening balance line
            result.Add(new LedgerReportModel
            {
                TransactionDate = startDate.ToString("dd/MM/yyyy"),
                TransactionType = "System",
                ReferenceNumber = "OB",
                Description = "Opening Balance",
                Debit = 0,
                Credit = 0,
                Balance = runningBalance
            });

            // Filter and sort period entries
            var periodEntries = glEntries
                .Where(x => x.TransactionDate >= startDate && x.TransactionDate <= endDate)
                .OrderBy(x => x.TransactionDate)
                .ThenBy(x => x.LedgerId)
                .ToList();

            foreach (var entry in periodEntries)
            {
                decimal debit = entry.Debit;
                decimal credit = entry.Credit;

                // Apply correct sign convention
                runningBalance += isCreditNormal ? credit - debit : debit - credit;

                result.Add(new LedgerReportModel
                {
                    TransactionDate = entry.TransactionDate.ToString("dd/MM/yyyy"),
                    TransactionType = "-",
                    ReferenceNumber = entry.ReferenceNumber ?? "-",
                    Description = entry.Description ?? "-",
                    Debit = debit,
                    Credit = credit,
                    Balance = runningBalance
                });
            }

            return result;
        }


        private async Task<List<FinancialStatementReportModel>> GenerateProfitLossData(DateTime startDate, DateTime endDate)
        {
            var accounts = (await _unitOfWork.ChartOfAccounts.GetAllAsync())
                .Where(a => a.IsActive && (a.AccountType == "Income" || a.AccountType == "Expense"))
                .ToList();

            var glEntries = await _unitOfWork.GeneralLedgers.GetAllAsync();

            var result = new List<FinancialStatementReportModel>();

            foreach (var account in accounts)
            {
                var periodEntries = glEntries
                    .Where(x => x.AccountId == account.AccountId && x.TransactionDate >= startDate && x.TransactionDate <= endDate)
                    .ToList();

                decimal totalDebit = periodEntries.Sum(x => x.Debit ?? 0);
                decimal totalCredit = periodEntries.Sum(x => x.Credit ?? 0);

                decimal amount = 0;
                if (account.AccountType == "Income")
                {
                    amount = totalCredit - totalDebit;
                }
                else
                {
                    amount = totalDebit - totalCredit;
                }

                if (amount != 0)
                {
                    result.Add(new FinancialStatementReportModel
                    {
                        GroupName = account.AccountType,
                        AccountCode = account.AccountCode,
                        AccountName = account.AccountName,
                        Amount = amount
                    });
                }
            }

            return result.OrderBy(x => x.GroupName == "Income" ? 1 : 2).ThenBy(x => x.AccountCode).ToList();
        }

        private async Task<List<FinancialStatementReportModel>> GenerateBalanceSheetData(DateTime date)
        {
            var accounts = (await _unitOfWork.ChartOfAccounts.GetAllAsync()).Where(a => a.IsActive).ToList();
            var glEntries = await _unitOfWork.GeneralLedgers.GetAllAsync();

            var result = new List<FinancialStatementReportModel>();

            decimal totalIncome = 0;
            decimal totalExpense = 0;

            foreach (var account in accounts)
            {
                var priorEntries = glEntries.Where(x => x.AccountId == account.AccountId && x.TransactionDate <= date).ToList();
                decimal totalDebit = priorEntries.Sum(x => x.Debit ?? 0);
                decimal totalCredit = priorEntries.Sum(x => x.Credit ?? 0);
                decimal baseOpening = account.OpeningBalance ?? 0;

                if (account.AccountType == "Asset")
                {
                    decimal balance = baseOpening + totalDebit - totalCredit;
                    if (balance != 0)
                    {
                        result.Add(new FinancialStatementReportModel
                        {
                            GroupName = "Assets",
                            AccountCode = account.AccountCode,
                            AccountName = account.AccountName,
                            Amount = balance
                        });
                    }
                }
                else if (account.AccountType == "Liability")
                {
                    decimal balance = baseOpening + totalCredit - totalDebit;
                    if (balance != 0)
                    {
                        result.Add(new FinancialStatementReportModel
                        {
                            GroupName = "Liabilities",
                            AccountCode = account.AccountCode,
                            AccountName = account.AccountName,
                            Amount = balance
                        });
                    }
                }
                else if (account.AccountType == "Equity")
                {
                    decimal balance = baseOpening + totalCredit - totalDebit;
                    if (balance != 0)
                    {
                        result.Add(new FinancialStatementReportModel
                        {
                            GroupName = "Equity",
                            AccountCode = account.AccountCode,
                            AccountName = account.AccountName,
                            Amount = balance
                        });
                    }
                }
                else if (account.AccountType == "Parties")
                {
                    decimal balance = baseOpening + totalDebit - totalCredit;
                    if (balance > 0)
                    {
                        result.Add(new FinancialStatementReportModel
                        {
                            GroupName = "Assets",
                            AccountCode = account.AccountCode,
                            AccountName = account.AccountName + " (Receivable)",
                            Amount = balance
                        });
                    }
                    else if (balance < 0)
                    {
                        result.Add(new FinancialStatementReportModel
                        {
                            GroupName = "Liabilities",
                            AccountCode = account.AccountCode,
                            AccountName = account.AccountName + " (Payable)",
                            Amount = -balance
                        });
                    }
                }
                else if (account.AccountType == "Income")
                {
                    totalIncome += (totalCredit - totalDebit);
                }
                else if (account.AccountType == "Expense")
                {
                    totalExpense += (totalDebit - totalCredit);
                }
            }

            decimal retainedEarnings = totalIncome - totalExpense;
            result.Add(new FinancialStatementReportModel
            {
                GroupName = "Equity",
                AccountCode = "RE-001",
                AccountName = "Retained Earnings (Current Profit/Loss)",
                Amount = retainedEarnings
            });

            return result.OrderBy(x => x.GroupName == "Assets" ? 1 : x.GroupName == "Liabilities" ? 2 : 3)
                         .ThenBy(x => x.AccountCode).ToList();
        }

        private async Task<List<VoucherReportModel>> GenerateVoucherRegisterData(DateTime startDate, DateTime endDate, string? typeFilter, string? statusFilter)
        {
            var startOnly = DateOnly.FromDateTime(startDate);
            var endOnly = DateOnly.FromDateTime(endDate);

            var vouchers = await _unitOfWork.Vouchers.GetAllAsync();
            var lines = await _unitOfWork.VoucherLines.GetAllAsync();
            var accounts = await _unitOfWork.ChartOfAccounts.GetAllAsync();

            var filteredVouchers = vouchers
                .Where(v => v.VoucherDate >= startOnly && v.VoucherDate <= endOnly);

            if (!string.IsNullOrEmpty(typeFilter) && typeFilter != "All")
            {
                filteredVouchers = filteredVouchers.Where(v => v.VoucherType.Equals(typeFilter, StringComparison.OrdinalIgnoreCase));
            }

            // Default to Approved only when no explicit status filter is provided
            // This prevents Draft/Pending unposted vouchers from appearing in accounting reports by default
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                filteredVouchers = filteredVouchers.Where(v => v.Status.Equals(statusFilter, StringComparison.OrdinalIgnoreCase));
            }
            else if (string.IsNullOrEmpty(statusFilter))
            {
                // Default: only show posted (Approved) vouchers
                filteredVouchers = filteredVouchers.Where(v => v.Status == "Approved");
            }

            var result = new List<VoucherReportModel>();

            foreach (var v in filteredVouchers.OrderBy(v => v.VoucherDate).ThenBy(v => v.VoucherNumber))
            {
                var vLines = lines.Where(l => l.VoucherId == v.VoucherId).OrderBy(l => l.SortOrder).ToList();
                foreach (var line in vLines)
                {
                    var acc = accounts.FirstOrDefault(a => a.AccountId == line.AccountId);
                    result.Add(new VoucherReportModel
                    {
                        VoucherNumber = v.VoucherNumber,
                        VoucherDate = v.VoucherDate.ToString("dd/MM/yyyy"),
                        VoucherType = v.VoucherType,
                        Reference = v.Reference ?? "-",
                        Narration = v.Narration ?? "-",
                        Status = v.Status,
                        AccountCode = acc?.AccountCode ?? "-",
                        AccountName = acc?.AccountName ?? "-",
                        LineDescription = line.Description ?? "-",
                        Debit = line.Debit,
                        Credit = line.Credit
                    });
                }
            }

            return result;
        }

        #endregion

        #region Report Models

        public class TrialBalanceReportModel
        {
            public string AccountCode { get; set; } = null!;
            public string AccountName { get; set; } = null!;
            public string AccountType { get; set; } = null!;
            public decimal ClosingDebit { get; set; }
            public decimal ClosingCredit { get; set; }
        }

        public class LedgerReportModel
        {
            public string TransactionDate { get; set; } = null!;
            public string TransactionType { get; set; } = null!;
            public string ReferenceNumber { get; set; } = null!;
            public string Description { get; set; } = null!;
            public decimal Debit { get; set; }
            public decimal Credit { get; set; }
            public decimal Balance { get; set; }
        }

        public class FinancialStatementReportModel
        {
            public string GroupName { get; set; } = null!;
            public string AccountCode { get; set; } = null!;
            public string AccountName { get; set; } = null!;
            public decimal Amount { get; set; }
        }

        public class VoucherReportModel
        {
            public string VoucherNumber { get; set; } = null!;
            public string VoucherDate { get; set; } = null!;
            public string VoucherType { get; set; } = null!;
            public string Reference { get; set; } = null!;
            public string Narration { get; set; } = null!;
            public string Status { get; set; } = null!;
            public string AccountCode { get; set; } = null!;
            public string AccountName { get; set; } = null!;
            public string LineDescription { get; set; } = null!;
            public decimal Debit { get; set; }
            public decimal Credit { get; set; }
        }

        #endregion
    }
}
