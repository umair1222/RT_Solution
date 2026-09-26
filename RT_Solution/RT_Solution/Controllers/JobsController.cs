using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ImplementationLayer.UnitOfWork;
using DataBaseLayer.Models;
using Cronos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RT_Solution.BackgroundJobs;

namespace RT_Solution.Controllers
{
    public class JobsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceScopeFactory _scopeFactory;

        public JobsController(IUnitOfWork unitOfWork, IServiceScopeFactory scopeFactory)
        {
            _unitOfWork = unitOfWork;
            _scopeFactory = scopeFactory;
        }

        // GET: Jobs/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var jobs = await _unitOfWork.BackgroundJobs.GetAllAsync();
            return View(jobs.OrderBy(j => j.SortOrder).ThenBy(j => j.JobName));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleJob(int id, bool isActive)
        {
            var job = await _unitOfWork.BackgroundJobs.GetByIdAsync(id);
            if (job != null)
            {
                job.IsActive = isActive;
                job.UpdatedAt = DateTime.UtcNow;
                
                if (isActive)
                {
                    try
                    {
                        var expression = CronExpression.Parse(job.CronExpression, CronFormat.Standard);
                        job.NextRun = expression.GetNextOccurrence(DateTime.UtcNow);
                    }
                    catch (CronFormatException)
                    {
                        job.NextRun = DateTime.UtcNow.AddMinutes(15);
                    }
                }
                else
                {
                    job.NextRun = null;
                    job.Status = "Idle";
                    job.Progress = 0;
                }

                _unitOfWork.BackgroundJobs.Update(job);
                await _unitOfWork.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Job not found." });
        }

        [HttpPost]
        public async Task<IActionResult> RunJobNow(int id)
        {
            var job = await _unitOfWork.BackgroundJobs.GetByIdAsync(id);
            if (job == null)
            {
                return Json(new { success = false, message = "Job not found." });
            }

            if (job.Status == "Running")
            {
                return Json(new { success = false, message = "Job is already running." });
            }

            // Update status to Running in the DB
            job.Status = "Running";
            job.Progress = 0;
            job.LastRun = DateTime.UtcNow;
            job.UpdatedAt = DateTime.UtcNow;
            
            _unitOfWork.BackgroundJobs.Update(job);
            await _unitOfWork.SaveChangesAsync();

            // Run job asynchronously in the background using a separate scope
            _ = Task.Run(async () =>
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var dispatcher = scope.ServiceProvider.GetRequiredService<JobDispatcherInvocable>();
                        await dispatcher.RunJobAsync(job.JobId, job.JobName, job.CronExpression);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error running manual job execution for ID {job.JobId}: {ex.Message}");
                }
            });

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCron(int id, string cron)
        {
            var job = await _unitOfWork.BackgroundJobs.GetByIdAsync(id);
            if (job != null)
            {
                if (string.IsNullOrWhiteSpace(cron))
                {
                    return Json(new { success = false, message = "Cron Expression cannot be empty." });
                }

                try
                {
                    var expression = CronExpression.Parse(cron, CronFormat.Standard);
                    job.CronExpression = cron;
                    job.UpdatedAt = DateTime.UtcNow;
                    
                    if (job.IsActive)
                    {
                        job.NextRun = expression.GetNextOccurrence(DateTime.UtcNow);
                    }
                }
                catch (CronFormatException)
                {
                    return Json(new { success = false, message = "Invalid Cron Expression format." });
                }

                _unitOfWork.BackgroundJobs.Update(job);
                await _unitOfWork.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Job not found." });
        }

        [HttpGet]
        public async Task<IActionResult> GetJobStatuses()
        {
            var jobs = await _unitOfWork.BackgroundJobs.GetAllAsync();
            
            var result = jobs.Select(j => new {
                j.JobId,
                j.Progress,
                j.Status,
                j.IsActive,
                LastRun = j.LastRun?.ToString("MM/dd/yyyy HH:mm:ss") ?? "Never",
                NextRun = j.NextRun?.ToString("MM/dd/yyyy HH:mm:ss") ?? "Not Scheduled"
            });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetPerformanceReportData(int id)
        {
            var logs = await _unitOfWork.BackgroundJobLogs.FindAsync(l => l.JobId == id);
            
            var result = logs
                .OrderBy(l => l.ExecutedAt)
                .Skip(Math.Max(0, logs.Count - 15))
                .Select(l => new
                {
                    ExecutedAt = l.ExecutedAt.ToLocalTime().ToString("MM/dd HH:mm"),
                    DurationSeconds = Math.Round((double)l.DurationMs / 1000.0, 2),
                    l.Status,
                    l.RetryCount
                })
                .ToList();

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetJobMetrics()
        {
            var logs = await _unitOfWork.BackgroundJobLogs.GetAllAsync();
            if (!logs.Any())
            {
                return Json(new { totalRuns = 0, failRate = 0, avgTime = 0, retryRate = 0 });
            }

            int totalRuns = logs.Count;
            int failedRuns = logs.Count(l => l.Status == "Failed");
            double failRate = Math.Round((double)failedRuns / totalRuns * 100, 1);
            double avgTime = Math.Round(logs.Average(l => l.DurationMs) / 1000.0, 2);
            
            int totalRetries = logs.Sum(l => l.RetryCount);
            double retryRate = Math.Round((double)totalRetries / totalRuns * 100, 1);

            return Json(new
            {
                totalRuns,
                failRate,
                avgTime,
                retryRate
            });
        }
    }
}
