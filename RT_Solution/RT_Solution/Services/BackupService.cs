using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace RT_Solution.Services
{
    public interface IBackupService
    {
        Task ExecuteBackupAsync(Func<int, Task> reportProgress);
    }

    public class BackupService : IBackupService
    {
        private readonly string _connectionString;
        private readonly string _backupFolder;

        public BackupService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("DefaultConnection connection string is missing.");
            
            // Use configured backup path or fallback to a standard Backups folder in project directory
            _backupFolder = configuration["BackgroundJobs:BackupFolder"] 
                ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
        }

        public async Task ExecuteBackupAsync(Func<int, Task> reportProgress)
        {
            await reportProgress(5);
            
            // Create backup directory if it doesn't exist
            if (!Directory.Exists(_backupFolder))
            {
                Directory.CreateDirectory(_backupFolder);
            }
            
            await reportProgress(15);
            
            // Parse Database name from connection string
            var builder = new SqlConnectionStringBuilder(_connectionString);
            string dbName = builder.InitialCatalog;
            
            if (string.IsNullOrEmpty(dbName))
            {
                throw new InvalidOperationException("Initial Catalog (Database name) could not be parsed from the connection string.");
            }
            
            string fileName = $"{dbName}_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            string fullPath = Path.Combine(_backupFolder, fileName);
            
            await reportProgress(30);

            // Execute SQL backup query
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.FireInfoMessageEventOnUserErrors = true;
                await connection.OpenAsync();
                
                await reportProgress(45);
                
                // Construct BACKUP DATABASE command
                if (!System.Text.RegularExpressions.Regex.IsMatch(dbName, @"^[a-zA-Z0-9_]+$"))
                {
                    throw new InvalidOperationException($"Invalid database name: '{dbName}'");
                }
                
                string sql = $@"BACKUP DATABASE [{dbName}] TO DISK = @BackupPath WITH FORMAT, INIT, NAME = @BackupName, SKIP, NOREWIND, NOUNLOAD, STATS = 10";
                
                using (var command = new SqlCommand(sql, connection))
                {
                    command.CommandTimeout = 600; // 10 minutes timeout
                    command.Parameters.AddWithValue("@BackupPath", fullPath);
                    command.Parameters.AddWithValue("@BackupName", $"Full Backup of {dbName} at {DateTime.Now}");
                    
                    await reportProgress(60);
                    
                    connection.InfoMessage += async (sender, e) =>
                    {
                        // SQL Server reports stats like: "10 percent processed.", "20 percent processed." etc.
                        if (e.Message.Contains("percent processed", StringComparison.OrdinalIgnoreCase))
                        {
                            var parts = e.Message.Split(' ');
                            if (parts.Length > 0 && int.TryParse(parts[0], out int percent))
                            {
                                // Map 0-100% database stats to 60-95% overall progress
                                int overallProgress = 60 + (int)(percent * 0.35);
                                await reportProgress(overallProgress);
                            }
                        }
                    };
                    
                    await command.ExecuteNonQueryAsync();
                }
            }
            
            await reportProgress(100);
        }
    }
}
