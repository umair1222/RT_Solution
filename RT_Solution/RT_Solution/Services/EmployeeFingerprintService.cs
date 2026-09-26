using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataBaseLayer.Models;
using ImplementationLayer.UnitOfWork;

namespace RT_Solution.Services
{
    public interface IEmployeeFingerprintService
    {
        Task EnsureTableExistsAsync();
        Task<bool> EnrollFingerprintAsync(int employeeId, int fingerIndex, string templateData);
        Task<BiometricAttendanceResult> RegisterAttendanceAsync(string scannedFeature);
    }

    public class BiometricAttendanceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public string EmployeeCode { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Designation { get; set; } = null!;
        public string Time { get; set; } = null!;
    }

    public class EmployeeFingerprintService : IEmployeeFingerprintService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBiometricService _biometricService;

        public EmployeeFingerprintService(IUnitOfWork unitOfWork, IBiometricService biometricService)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _biometricService = biometricService ?? throw new ArgumentNullException(nameof(biometricService));
        }

        public async Task EnsureTableExistsAsync()
        {
            await _unitOfWork.Employees.EnsureFingerprintTableExistsAsync();
        }

        public async Task<bool> EnrollFingerprintAsync(int employeeId, int fingerIndex, string templateData)
        {
            // 1. Save in traditional EmployeeFingerprints via EF Core for backward compatibility
            var existing = (await _unitOfWork.EmployeeFingerprints.FindAsync(f => 
                f.EmployeeId == employeeId && f.FingerIndex == fingerIndex)).FirstOrDefault();

            if (existing != null)
            {
                existing.TemplateData = templateData;
                _unitOfWork.EmployeeFingerprints.Update(existing);
            }
            else
            {
                var newFingerprint = new EmployeeFingerprint
                {
                    EmployeeId = employeeId,
                    FingerIndex = fingerIndex,
                    TemplateData = templateData,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.EmployeeFingerprints.AddAsync(newFingerprint);
            }
            await _unitOfWork.SaveChangesAsync();

            // 2. Save in employee_fingers table as BLOB (raw binary) via EmployeeRepository
            byte[] fingerprintBlob = Convert.FromBase64String(templateData);
            await _unitOfWork.Employees.EnrollFingerprintBlobAsync(employeeId, fingerIndex, fingerprintBlob);

            return true;
        }

        public async Task<BiometricAttendanceResult> RegisterAttendanceAsync(string scannedFeature)
        {
            // Load templates from employee_fingers BLOB table via EmployeeRepository
            var blobDtos = await _unitOfWork.Employees.GetAllFingerprintBlobsAsync();
            var activeTemplates = new List<EmployeeFingerprint>();

            foreach (var dto in blobDtos)
            {
                activeTemplates.Add(new EmployeeFingerprint
                {
                    EmployeeId = dto.EmployeeId,
                    FingerIndex = dto.FingerIndex,
                    TemplateData = Convert.ToBase64String(dto.Blob)
                });
            }

            var activeEmployees = await _unitOfWork.Employees.FindAsync(e => e.IsActive);
            var employeeMap = activeEmployees.ToDictionary(e => e.EmployeeId);

            // Filter templates to active employees
            var filteredTemplates = activeTemplates.Where(t => employeeMap.ContainsKey(t.EmployeeId)).ToList();

            var matchedTemplate = _biometricService.IdentifyFingerprint(scannedFeature, filteredTemplates);
            if (matchedTemplate == null)
            {
                return new BiometricAttendanceResult
                {
                    Success = false,
                    Message = "Fingerprint not recognized. Please scan again or enroll first."
                };
            }

            var employee = employeeMap[matchedTemplate.EmployeeId];
            var today = DateOnly.FromDateTime(DateTime.Today);
            
            var existing = (await _unitOfWork.Attendances.FindAsync(a => 
                a.EmployeeId == employee.EmployeeId && a.AttendanceDate == today)).FirstOrDefault();

            string actionType;
            DateTime timestamp = DateTime.Now;

            if (existing == null)
            {
                var newAttendance = new Attendance
                {
                    EmployeeId = employee.EmployeeId,
                    AttendanceDate = today,
                    CheckInTime = timestamp,
                    Status = "Present",
                    CompanyId = employee.CompanyId ?? 1,
                    ShopId = employee.ShopId ?? 1
                };
                await _unitOfWork.Attendances.AddAsync(newAttendance);
                actionType = "Check-In";
            }
            else
            {
                if (existing.CheckOutTime.HasValue)
                {
                    existing.CheckOutTime = timestamp;
                    actionType = "Update Check-Out";
                }
                else
                {
                    existing.CheckOutTime = timestamp;
                    actionType = "Check-Out";
                }

                if (existing.CheckInTime.HasValue)
                {
                    var diff = timestamp - existing.CheckInTime.Value;
                    existing.WorkingHours = (decimal)Math.Round(diff.TotalHours, 2);
                }
                
                _unitOfWork.Attendances.Update(existing);
            }

            await _unitOfWork.SaveChangesAsync();

            return new BiometricAttendanceResult
            {
                Success = true,
                Message = $"{employee.FirstName} {employee.LastName} {actionType} successful.",
                EmployeeName = $"{employee.FirstName} {employee.LastName}",
                EmployeeCode = employee.EmployeeCode,
                Action = actionType,
                Department = employee.Department,
                Designation = employee.Designation ?? "N/A",
                Time = timestamp.ToString("hh:mm tt")
            };
        }
    }
}
