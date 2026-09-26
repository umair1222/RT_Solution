using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RT_Solution.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;

namespace RT_Solution.Controllers
{
    public class HRController : BaseController
    {
        private readonly IBiometricService _biometricService;
        private readonly IEmployeeFingerprintService _fingerprintService;
        private readonly IWebHostEnvironment? _hostEnvironment;

        public HRController(IUnitOfWork uow, IBiometricService biometricService, IEmployeeFingerprintService? fingerprintService = null, IWebHostEnvironment? hostEnvironment = null) : base(uow)
        {
            _biometricService = biometricService;
            _fingerprintService = fingerprintService ?? new EmployeeFingerprintService(uow, biometricService);
            _hostEnvironment = hostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _unitOfWork.Employees.GetAllAsync();
            var attendance = await _unitOfWork.Attendances.FindAsync(a => a.AttendanceDate == DateOnly.FromDateTime(DateTime.Today));
            
            ViewBag.TotalEmployees = employees.Count();
            ViewBag.ActiveEmployees = employees.Count(e => e.IsActive);
            ViewBag.PresentToday = attendance.Count(a => a.Status == "Present");
            
            return View();
        }

        #region Employee Management
        public async Task<IActionResult> Employees()
        {
            var employees = (await _unitOfWork.Employees.GetAllAsync())
                .OrderByDescending(e => e.CreatedAt).ToList();
            return View(employees);
        }

        public async Task<IActionResult> EmployeeForm(int? id)
        {
            ViewBag.Locations = await _unitOfWork.Locations.GetAllAsync();
            ViewBag.Managers = await _unitOfWork.Employees.FindAsync(e => e.IsActive);

            if (id.HasValue && id > 0)
            {
                var employee = await _unitOfWork.Employees.GetByIdAsync(id.Value);
                if (employee == null) return NotFound();
                return View(employee);
            }

            var model = new Employee 
            { 
                IsActive = true, 
                JoiningDate = DateOnly.FromDateTime(DateTime.Today) 
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEmployee(Employee model, IFormFile? employeeImageFile)
        {
            try
            {
                if (employeeImageFile != null)
                {
                    model.ImageUrl = await SaveResizedImage(employeeImageFile, @"uploads\employees", model.ImageUrl);
                }

                if (model.EmployeeId > 0)
                {
                    var existing = await _unitOfWork.Employees.GetByIdAsync(model.EmployeeId);
                    if (existing == null) return Json(new { success = false, message = "Employee not found." });

                    existing.FirstName = model.FirstName;
                    existing.LastName = model.LastName;
                    existing.Email = model.Email;
                    existing.PhoneNumber = model.PhoneNumber;
                    existing.DateOfBirth = model.DateOfBirth;
                    existing.Gender = model.Gender;
                    existing.Address = model.Address;
                    existing.Department = model.Department;
                    existing.Designation = model.Designation;
                    existing.JoiningDate = model.JoiningDate;
                    existing.ReportingTo = model.ReportingTo;
                    existing.LocationId = model.LocationId;
                    existing.BasicSalary = model.BasicSalary;
                    existing.IsActive = model.IsActive;
                    if (!string.IsNullOrEmpty(model.ImageUrl))
                    {
                        existing.ImageUrl = model.ImageUrl;
                    }

                    _unitOfWork.Employees.Update(existing);
                }
                else
                {
                    var count = (await _unitOfWork.Employees.GetAllAsync()).Count() + 1;
                    model.EmployeeCode = $"EMP-{count:D4}";
                    model.CreatedAt = DateTime.UtcNow;
                    await _unitOfWork.Employees.AddAsync(model);

                    // Auto-create Chart of Account
                    var acc = new ChartOfAccount
                    {
                        AccountCode = "EXP-E-" + model.EmployeeCode,
                        AccountName = "Salary Payable - " + model.FirstName + " " + model.LastName,
                        AccountType = "Liability",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        SortOrder = 0
                    };
                    await _unitOfWork.ChartOfAccounts.AddAsync(acc);
                }
                await _unitOfWork.SaveChangesAsync();
                return Json(new { success = true, message = "Employee saved successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region Shifts
        public async Task<IActionResult> Shifts()
        {
            var shifts = await _unitOfWork.EmployeeShifts.GetAllAsync();
            return View(shifts);
        }
        #endregion

        #region Attendance
        public async Task<IActionResult> Attendance()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var employees = await _unitOfWork.Employees.FindAsync(e => e.IsActive);
            var attendance = await _unitOfWork.Attendances.FindAsync(a => a.AttendanceDate == today);
            
            ViewBag.Employees = employees;
            return View(attendance);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAttendance([FromBody] List<Attendance> records)
        {
            foreach (var rec in records)
            {
                var existing = (await _unitOfWork.Attendances.FindAsync(a => a.EmployeeId == rec.EmployeeId && a.AttendanceDate == rec.AttendanceDate)).FirstOrDefault();
                if (existing != null)
                {
                    existing.Status = rec.Status;
                    existing.CheckInTime = rec.CheckInTime;
                    existing.CheckOutTime = rec.CheckOutTime;
                    _unitOfWork.Attendances.Update(existing);
                }
                else
                {
                    await _unitOfWork.Attendances.AddAsync(rec);
                }
            }
            await _unitOfWork.SaveChangesAsync();
            return Json(new { success = true });
        }
        #endregion

        #region Biometric Fingerprint Attendance
        [HttpGet]
        public IActionResult BiometricAttendance()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeesForBiometrics()
        {
            try
            {
                var employees = await _unitOfWork.Employees.FindAsync(e => e.IsActive);
                var fingerprints = await _unitOfWork.EmployeeFingerprints.GetAllAsync();
                
                var fingerprintEmpIds = new HashSet<int>(fingerprints.Select(f => f.EmployeeId));
                
                var data = employees.OrderBy(e => e.FirstName).Select(e => new
                {
                    employeeId = e.EmployeeId,
                    employeeCode = e.EmployeeCode,
                    fullName = $"{e.FirstName} {e.LastName}",
                    hasFingerprints = fingerprintEmpIds.Contains(e.EmployeeId)
                }).ToList();

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> EnrollFingerprint([FromBody] EnrollDto model)
        {
            if (model == null || string.IsNullOrEmpty(model.TemplateData))
                return Json(new { success = false, message = "Invalid fingerprint data." });

            try
            {
                var employee = await _unitOfWork.Employees.GetByIdAsync(model.EmployeeId);
                if (employee == null)
                    return Json(new { success = false, message = "Employee not found." });

                await _fingerprintService.EnrollFingerprintAsync(model.EmployeeId, model.FingerIndex, model.TemplateData);

                return Json(new { success = true, message = $"Fingerprint template registered successfully in employee_fingers blob for {employee.FirstName} {employee.LastName}." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RegisterThumbAttendance([FromBody] VerifyDto model)
        {
            if (model == null || string.IsNullOrEmpty(model.ScannedFeature))
                return Json(new { success = false, message = "No scanned fingerprint data received." });

            try
            {
                var result = await _fingerprintService.RegisterAttendanceAsync(model.ScannedFeature);

                if (!result.Success)
                {
                    return Json(new { success = false, message = result.Message });
                }

                return Json(new {
                    success = true,
                    message = result.Message,
                    employeeName = result.EmployeeName,
                    employeeCode = result.EmployeeCode,
                    department = result.Department,
                    designation = result.Designation,
                    action = result.Action,
                    time = result.Time
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region Payroll
        public async Task<IActionResult> Payroll()
        {
            var payrolls = await _unitOfWork.Payrolls.GetAllAsync();
            return View(payrolls);
        }

        [HttpPost]
        public async Task<IActionResult> GeneratePayroll(int month, int year)
        {
            var employees = await _unitOfWork.Employees.FindAsync(e => e.IsActive);
            var date = new DateOnly(year, month, 1);
            
            foreach (var emp in employees)
            {
                var existing = (await _unitOfWork.Payrolls.FindAsync(p => p.EmployeeId == emp.EmployeeId && p.PayrollMonth == date)).FirstOrDefault();
                if (existing != null) continue;

                var payroll = new Payroll
                {
                    EmployeeId = emp.EmployeeId,
                    PayrollMonth = date,
                    BasicSalary = emp.BasicSalary ?? 0,
                    GrossSalary = emp.BasicSalary ?? 0,
                    NetSalary = emp.BasicSalary ?? 0,
                    PaymentStatus = "Pending",
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Payrolls.AddAsync(payroll);
            }
            await _unitOfWork.SaveChangesAsync();
            return Json(new { success = true });
        }
        #endregion

        #region Helpers
        private async Task<string> SaveResizedImage(IFormFile file, string folder, string? oldImage, int width = 500, int height = 500)
        {
            if (_hostEnvironment == null)
            {
                throw new InvalidOperationException("Host environment is not configured. Cannot save images.");
            }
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
        #endregion
    }

    #region Data Transfer Objects (DTOs)
    public class EnrollDto
    {
        public int EmployeeId { get; set; }
        public int FingerIndex { get; set; }
        public string TemplateData { get; set; } = null!;
    }

    public class VerifyDto
    {
        public string ScannedFeature { get; set; } = null!;
    }
    #endregion
}
