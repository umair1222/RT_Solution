using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ImplementationLayer.UnitOfWork;
using DataBaseLayer.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RT_Solution.Controllers
{
    public class LoyaltySetupController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public LoyaltySetupController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: LoyaltySetup
        public async Task<IActionResult> Index()
        {
            var types = await _unitOfWork.LoyaltyTypes.GetAllAsync();
            var programs = (await _unitOfWork.LoyaltyPrograms.GetAllAsync())
                            .OrderByDescending(p => p.IsActive)
                            .ThenByDescending(p => p.StartDate)
                            .ToList();
            
            // Populate LoyaltyType and CustomerGroup navigation references
            var allGroups = (await _unitOfWork.CustomerGroups.GetAllAsync()).ToList();
            foreach (var prog in programs)
            {
                if (prog.LoyaltyTypeId.HasValue)
                    prog.LoyaltyType = await _unitOfWork.LoyaltyTypes.GetByIdAsync(prog.LoyaltyTypeId.Value);

                if (prog.CustomerGroupId.HasValue)
                    prog.CustomerGroup = allGroups.FirstOrDefault(g => g.CustomerGroupId == prog.CustomerGroupId.Value);
            }

            ViewBag.Types = types;
            ViewBag.Programs = programs;
            
            return View();
        }

        #region Setup 1: Loyalty Types
        [HttpGet]
        public async Task<IActionResult> Types()
        {
            var types = await _unitOfWork.LoyaltyTypes.GetAllAsync();
            return View(types);
        }

        [HttpGet]
        public async Task<IActionResult> TypeForm(int? id)
        {
            if (id.HasValue && id > 0)
            {
                var type = await _unitOfWork.LoyaltyTypes.GetByIdAsync(id.Value);
                if (type == null) return NotFound();
                return View(type);
            }
            return View(new LoyaltyType { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> UpsertType(LoyaltyType model)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                                    .SelectMany(x => x.Errors)
                                    .Select(x => x.ErrorMessage + " " + x.Exception?.Message));
                System.IO.File.WriteAllText("d:\\My Project\\RT_Solution\\modelstate_errors.txt", "UpsertType: " + errors);
            }
            if (ModelState.IsValid)
            {
                if (model.LoyaltyTypeId > 0)
                {
                    _unitOfWork.LoyaltyTypes.Update(model);
                }
                else
                {
                    model.CreatedAt = DateTime.UtcNow;
                    await _unitOfWork.LoyaltyTypes.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("TypeForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteType(int id)
        {
            await _unitOfWork.ExecuteStrategyAsync(async () =>
            {
                var type = await _unitOfWork.LoyaltyTypes.GetByIdAsync(id);
                if (type != null)
                {
                    _unitOfWork.LoyaltyTypes.Remove(type);
                    await _unitOfWork.SaveChangesAsync();
                }
            });
            return Json(new { success = true });
        }
        #endregion

        #region Setup 2: Loyalty Programs (Rewards)
        [HttpGet]
        public async Task<IActionResult> ProgramForm(int? id)
        {
            ViewBag.LoyaltyTypes = new SelectList(await _unitOfWork.LoyaltyTypes.GetAllAsync(), "LoyaltyTypeId", "TypeName");
            ViewBag.CustomerGroups = new SelectList(await _unitOfWork.CustomerGroups.GetAllAsync(), "CustomerGroupId", "GroupName");
            if (id.HasValue && id > 0)
            {
                var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(id.Value);
                if (program == null) return NotFound();
                ViewBag.LoyaltyTypes = new SelectList(await _unitOfWork.LoyaltyTypes.GetAllAsync(), "LoyaltyTypeId", "TypeName", program.LoyaltyTypeId);
                ViewBag.CustomerGroups = new SelectList(await _unitOfWork.CustomerGroups.GetAllAsync(), "CustomerGroupId", "GroupName", program.CustomerGroupId);
                return View(program);
            }
            return View(new LoyaltyProgram { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> UpsertProgram(LoyaltyProgram model)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                                    .SelectMany(x => x.Errors)
                                    .Select(x => x.ErrorMessage + " " + x.Exception?.Message));
                System.IO.File.WriteAllText("d:\\My Project\\RT_Solution\\modelstate_errors.txt", "UpsertProgram: " + errors);
            }
            if (ModelState.IsValid)
            {
                if (model.ProgramId > 0)
                {
                    _unitOfWork.LoyaltyPrograms.Update(model);
                }
                else
                {
                    await _unitOfWork.LoyaltyPrograms.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.LoyaltyTypes = new SelectList(await _unitOfWork.LoyaltyTypes.GetAllAsync(), "LoyaltyTypeId", "TypeName", model.LoyaltyTypeId);
            ViewBag.CustomerGroups = new SelectList(await _unitOfWork.CustomerGroups.GetAllAsync(), "CustomerGroupId", "GroupName", model.CustomerGroupId);
            return View("ProgramForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProgram(int id)
        {
            await _unitOfWork.ExecuteStrategyAsync(async () =>
            {
                var program = await _unitOfWork.LoyaltyPrograms.GetByIdAsync(id);
                if (program != null)
                {
                    _unitOfWork.LoyaltyPrograms.Remove(program);
                    await _unitOfWork.SaveChangesAsync();
                }
            });
            return Json(new { success = true });
        }
        #endregion

        #region POS Integration Endpoints
        [HttpGet]
        public async Task<IActionResult> GetCustomerByPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return Json(new { success = false, message = "Phone number is required" });

            var customer = (await _unitOfWork.Customers.FindAsync(c => c.PhoneNumber == phone)).FirstOrDefault();
            
            if (customer != null)
            {
                // Fetch points calculation
                var pointsRecords = await _unitOfWork.LoyaltyPoints.FindAsync(lp => lp.CustomerId == customer.CustomerId);
                decimal totalEarned = pointsRecords.Sum(lp => lp.PointsEarned ?? 0);
                decimal totalRedeemed = pointsRecords.Sum(lp => lp.PointsRedeemed ?? 0);
                decimal currentBalance = totalEarned - totalRedeemed;

                // Fetch the active loyalty program to get MinPoints threshold
                // Match program to customer's group (or a global program if no group-specific one exists)
                var allPrograms = await _unitOfWork.LoyaltyPrograms.FindAsync(p => p.IsActive);
                var activeProgram = allPrograms
                    .Where(p => 
                        (!p.StartDate.HasValue || p.StartDate <= DateTime.UtcNow) &&
                        (!p.EndDate.HasValue || p.EndDate >= DateTime.UtcNow))
                    .OrderByDescending(p => p.CustomerGroupId == customer.CustomerGroupId) // prefer group-specific
                    .ThenByDescending(p => p.PointsPerRupee)
                    .FirstOrDefault();

                int minPoints = (int)(activeProgram?.MinPoints ?? 0);
                bool canRedeem = currentBalance > 0 && currentBalance >= minPoints;
                int pointsNeeded = canRedeem ? 0 : Math.Max(0, minPoints - (int)currentBalance);

                return Json(new 
                { 
                    success = true, 
                    customer = new { 
                        customer.CustomerId, 
                        customer.CustomerName, 
                        customer.LoyaltyTier,
                        customer.CustomerGroupId
                    },
                    balance = currentBalance,
                    minPoints = minPoints,
                    canRedeem = canRedeem,
                    pointsNeeded = pointsNeeded
                });
            }
            
            return Json(new { success = false, message = "Customer not found." });
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer(string name, string phone, int? customerGroupId)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
            {
                return Json(new { success = false, message = "Name and phone number are required." });
            }

            var existing = (await _unitOfWork.Customers.FindAsync(c => c.PhoneNumber == phone)).FirstOrDefault();
            if (existing != null)
            {
                return Json(new { success = true, customerId = existing.CustomerId, name = existing.CustomerName, message = "Customer already exists." });
            }

            var count = (await _unitOfWork.Customers.GetAllAsync()).Count() + 1;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 1;
            int shopId = HttpContext.Session.GetInt32("ShopId") ?? 1;

            if (!customerGroupId.HasValue)
            {
                var walkIn = (await _unitOfWork.CustomerGroups.FindAsync(g => g.GroupName == "Walk-in")).FirstOrDefault();
                customerGroupId = walkIn?.CustomerGroupId;
            }

            var customer = new Customer
            {
                CustomerCode = $"CUST-{count:D4}",
                CustomerName = name,
                CustomerType = "Retail",
                PhoneNumber = phone,
                LoyaltyPoints = 0,
                LoyaltyTier = "Standard",
                TotalPurchases = 0,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CompanyId = companyId,
                ShopId = shopId,
                CustomerGroupId = customerGroupId
            };

            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, customerId = customer.CustomerId, name = customer.CustomerName });
        }
        #endregion
    }
}
