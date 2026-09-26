using System;
using System.Linq;
using System.Threading.Tasks;
using Coravel.Invocable;
using DataBaseLayer.Models;
using Microsoft.Extensions.DependencyInjection;
using RT_Solution.Services;
using Cronos;

namespace RT_Solution.BackgroundJobs
{
    public class JobDispatcherInvocable : IInvocable
    {
        private readonly IServiceProvider _serviceProvider;

        public JobDispatcherInvocable(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task Invoke()
        {
            var now = DateTime.UtcNow;
            
            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<RetailDbContext>();
                
                // Fetch active jobs that are not currently running and are due
                var dueJobs = db.BackgroundJobs
                    .Where(j => j.IsActive && j.Status != "Running" && (j.NextRun == null || j.NextRun <= now))
                    .ToList();

                foreach (var job in dueJobs)
                {
                    job.Status = "Running";
                    job.Progress = 0;
                    job.LastRun = now;
                    job.UpdatedAt = now;
                    
                    // Pre-calculate NextRun so that subsequent checks do not pick it up while it is running.
                    job.NextRun = CalculateNextRun(job.CronExpression);
                    db.BackgroundJobs.Update(job);
                }

                if (dueJobs.Any())
                {
                    await db.SaveChangesAsync();
                    
                    // Trigger actual job executions in background
                    foreach (var job in dueJobs)
                    {
                        int jobId = job.JobId;
                        string jobName = job.JobName;
                        string cronExpr = job.CronExpression;
                        _ = Task.Run(() => RunJobAsync(jobId, jobName, cronExpr));
                    }
                }
            }
        }

        public async Task RunJobAsync(int jobId, string jobName, string cronExpression)
        {
            var startTime = DateTime.UtcNow;
            string status = "Success";
            string? errorMsg = null;
            int retryCount = 0;

            try
            {
                if (jobName == "Database Backup")
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var backupService = scope.ServiceProvider.GetRequiredService<IBackupService>();
                        await backupService.ExecuteBackupAsync(async (progress) => 
                        {
                            await UpdateJobProgressAsync(jobId, "Running", progress);
                        });
                    }
                }
                else if (jobName == "Loyalty Point Calculation")
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var loyaltyService = scope.ServiceProvider.GetRequiredService<ILoyaltyService>();
                        await loyaltyService.CalculateLoyaltyPointsAsync(async (progress) =>
                        {
                            await UpdateJobProgressAsync(jobId, "Running", progress);
                        });
                    }
                }
                else
                {
                    // Simulated background work for other seeded tasks
                    int totalSteps = 10;
                    for (int i = 1; i <= totalSteps; i++)
                    {
                        await Task.Delay(2000); // 2 seconds per step (20 seconds total)
                        int progress = (int)((double)i / totalSteps * 100);
                        await UpdateJobProgressAsync(jobId, "Running", progress);
                    }
                }

                // Finalize job completion status
                await UpdateJobCompletionAsync(jobId, "Idle", 0);
            }
            catch (Exception ex)
            {
                status = "Failed";
                errorMsg = ex.Message;
                Console.WriteLine($"Error running background job {jobName} (ID: {jobId}): {ex}");
                await UpdateJobCompletionAsync(jobId, "Failed", 0);
            }
            finally
            {
                var endTime = DateTime.UtcNow;
                var durationMs = (int)(endTime - startTime).TotalMilliseconds;
                await WriteJobLogAsync(jobId, jobName, startTime, durationMs, status, errorMsg, retryCount);
            }
        }

        private async Task WriteJobLogAsync(int jobId, string jobName, DateTime executedAt, int durationMs, string status, string? errorMessage, int retryCount)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<RetailDbContext>();
                    var log = new BackgroundJobLog
                    {
                        JobId = jobId,
                        JobName = jobName,
                        ExecutedAt = executedAt,
                        DurationMs = durationMs,
                        Status = status,
                        ErrorMessage = errorMessage,
                        RetryCount = retryCount
                    };
                    db.BackgroundJobLogs.Add(log);
                    await db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write background job execution log: {ex.Message}");
            }
        }

        private async Task UpdateJobProgressAsync(int jobId, string status, int progress)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<RetailDbContext>();
                    var job = await db.BackgroundJobs.FindAsync(jobId);
                    if (job != null)
                    {
                        job.Status = status;
                        job.Progress = progress;
                        job.UpdatedAt = DateTime.UtcNow;
                        db.BackgroundJobs.Update(job);
                        await db.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to update progress for job {jobId}: {ex.Message}");
            }
        }

        private async Task UpdateJobCompletionAsync(int jobId, string status, int progress)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<RetailDbContext>();
                    var job = await db.BackgroundJobs.FindAsync(jobId);
                    if (job != null)
                    {
                        job.Status = status;
                        job.Progress = progress;
                        job.NextRun = CalculateNextRun(job.CronExpression);
                        job.UpdatedAt = DateTime.UtcNow;
                        db.BackgroundJobs.Update(job);
                        await db.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to finalize completion for job {jobId}: {ex.Message}");
            }
        }

        private DateTime? CalculateNextRun(string cronExpressionString)
        {
            try
            {
                var expression = Cronos.CronExpression.Parse(cronExpressionString, Cronos.CronFormat.Standard);
                return expression.GetNextOccurrence(DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing cron expression '{cronExpressionString}': {ex.Message}");
                return DateTime.UtcNow.AddMinutes(15); // Fallback
            }
        }
    }
}
