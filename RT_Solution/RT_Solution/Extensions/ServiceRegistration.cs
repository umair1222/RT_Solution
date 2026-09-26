using Microsoft.Extensions.DependencyInjection;
using RT_Solution.BackgroundJobs;
using RT_Solution.Services;

namespace RT_Solution.Extensions
{
    public static class ServiceRegistration
    {
        /// <summary>
        /// Registers all application business services, background workers, and schedulers.
        /// </summary>
        public static IServiceCollection AddCustomServices(this IServiceCollection services)
        {
            // Background Workers & Invocables
            services.AddTransient<JobDispatcherInvocable>();

            // Business & Infrastructure Services
            services.AddTransient<IBackupService, BackupService>();
            services.AddTransient<ILoyaltyService, LoyaltyService>();
            services.AddTransient<IBiometricService, BiometricService>();
            services.AddTransient<IEmployeeFingerprintService, EmployeeFingerprintService>();

            // Add new application services here in the future
            
            return services;
        }
    }
}

