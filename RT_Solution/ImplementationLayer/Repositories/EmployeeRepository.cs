using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(RetailDbContext context) : base(context) { }

        public async Task<Employee> GetEmployeeWithShiftsAsync(int employeeId)
        {
            return await _context.Employees
                .Include(e => e.EmployeeShifts)
                .Include(e => e.Attendances)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        }

        public async Task<List<Employee>> GetEmployeeByDepartmentAsync(string department)
        {
            return await _context.Employees
                .Where(e => e.Department == department && e.IsActive)
                .OrderBy(e => e.FirstName)
                .ToListAsync();
        }

        public async Task<Employee> GetByEmployeeCodeAsync(string employeeCode)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeCode == employeeCode);
        }

        public async Task<List<Employee>> GetActiveEmployeesAsync()
        {
            return await _context.Employees
                .Where(e => e.IsActive)
                .OrderBy(e => e.FirstName)
                .ToListAsync();
        }

        public async Task EnsureFingerprintTableExistsAsync()
        {
            var sql = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[employee_fingers]') AND type in (N'U'))
                BEGIN
                    CREATE TABLE [dbo].[employee_fingers] (
                        [FingerprintId] INT PRIMARY KEY IDENTITY(1,1),
                        [EmployeeId] INT NOT NULL,
                        [FingerIndex] INT NOT NULL,
                        [FingerprintBlob] VARBINARY(MAX) NOT NULL,
                        [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT [FK_employee_fingers_Employees] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([EmployeeId]) ON DELETE CASCADE
                    );
                END";

            await _context.Database.ExecuteSqlRawAsync(sql);
        }

        public async Task EnrollFingerprintBlobAsync(int employeeId, int fingerIndex, byte[] blob)
        {
            await EnsureFingerprintTableExistsAsync();

            var conn = _context.Database.GetDbConnection();
            bool exists = false;

            var checkSql = "SELECT COUNT(1) FROM employee_fingers WHERE EmployeeId = @empId AND FingerIndex = @fingerIdx";
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = checkSql;

                var pEmpId = cmd.CreateParameter();
                pEmpId.ParameterName = "@empId";
                pEmpId.Value = employeeId;
                cmd.Parameters.Add(pEmpId);

                var pFingerIdx = cmd.CreateParameter();
                pFingerIdx.ParameterName = "@fingerIdx";
                pFingerIdx.Value = fingerIndex;
                cmd.Parameters.Add(pFingerIdx);

                if (conn.State != ConnectionState.Open) await conn.OpenAsync();
                exists = Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
            }

            if (exists)
            {
                var updateSql = "UPDATE employee_fingers SET FingerprintBlob = @blob, CreatedAt = GETDATE() WHERE EmployeeId = @empId AND FingerIndex = @fingerIdx";
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = updateSql;

                    var pBlob = cmd.CreateParameter();
                    pBlob.ParameterName = "@blob";
                    pBlob.Value = blob;
                    cmd.Parameters.Add(pBlob);

                    var pEmpId = cmd.CreateParameter();
                    pEmpId.ParameterName = "@empId";
                    pEmpId.Value = employeeId;
                    cmd.Parameters.Add(pEmpId);

                    var pFingerIdx = cmd.CreateParameter();
                    pFingerIdx.ParameterName = "@fingerIdx";
                    pFingerIdx.Value = fingerIndex;
                    cmd.Parameters.Add(pFingerIdx);

                    if (conn.State != ConnectionState.Open) await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            else
            {
                var insertSql = "INSERT INTO employee_fingers (EmployeeId, FingerIndex, FingerprintBlob) VALUES (@empId, @fingerIdx, @blob)";
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = insertSql;

                    var pEmpId = cmd.CreateParameter();
                    pEmpId.ParameterName = "@empId";
                    pEmpId.Value = employeeId;
                    cmd.Parameters.Add(pEmpId);

                    var pFingerIdx = cmd.CreateParameter();
                    pFingerIdx.ParameterName = "@fingerIdx";
                    pFingerIdx.Value = fingerIndex;
                    cmd.Parameters.Add(pFingerIdx);

                    var pBlob = cmd.CreateParameter();
                    pBlob.ParameterName = "@blob";
                    pBlob.Value = blob;
                    cmd.Parameters.Add(pBlob);

                    if (conn.State != ConnectionState.Open) await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<List<EmployeeFingerBlobDto>> GetAllFingerprintBlobsAsync()
        {
            await EnsureFingerprintTableExistsAsync();

            var list = new List<EmployeeFingerBlobDto>();
            var selectSql = "SELECT EmployeeId, FingerIndex, FingerprintBlob FROM employee_fingers";

            var conn = _context.Database.GetDbConnection();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = selectSql;
                if (conn.State != ConnectionState.Open) await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new EmployeeFingerBlobDto
                        {
                            EmployeeId = reader.GetInt32(0),
                            FingerIndex = reader.GetInt32(1),
                            Blob = (byte[])reader.GetValue(2)
                        });
                    }
                }
            }

            return list;
        }
    }
}