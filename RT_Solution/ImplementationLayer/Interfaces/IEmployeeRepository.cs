using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public class EmployeeFingerBlobDto
    {
        public int EmployeeId { get; set; }
        public int FingerIndex { get; set; }
        public byte[] Blob { get; set; } = null!;
    }

    public interface IEmployeeRepository : IRepository<Employee>
    {
        Task<Employee> GetEmployeeWithShiftsAsync(int employeeId);
        Task<List<Employee>> GetEmployeeByDepartmentAsync(string department);
        Task<Employee> GetByEmployeeCodeAsync(string employeeCode);
        Task<List<Employee>> GetActiveEmployeesAsync();

        Task EnsureFingerprintTableExistsAsync();
        Task EnrollFingerprintBlobAsync(int employeeId, int fingerIndex, byte[] blob);
        Task<List<EmployeeFingerBlobDto>> GetAllFingerprintBlobsAsync();
    }
}