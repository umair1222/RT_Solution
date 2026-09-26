using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;
using ImplementationLayer.Repositories;
using ImplementationLayer.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Coravel;
using RT_Solution.BackgroundJobs;
using RT_Solution.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext with connection string from appsettings.json
builder.Services.AddDbContext<RetailDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions
            .EnableRetryOnFailure(maxRetryCount: 5)
            .UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

// Register Unit of Work and Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Register Services
builder.Services.AddHttpContextAccessor();

// Register Coravel Scheduler & Background Services
builder.Services.AddScheduler();
builder.Services.AddCustomServices();

// Session (used by BaseController to read the current username for permission checks)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


// Add MVC services (instead of Razor Pages)
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

var app = builder.Build();

// Apply migrations automatically on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<RetailDbContext>();
    try
    {
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            Console.WriteLine("Applying pending migrations...");
            dbContext.Database.Migrate();
            Console.WriteLine("✓ Migrations applied successfully!");
        }
        else
        {
            Console.WriteLine("✓ Database is up to date.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Error during migration: {ex.Message}");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseSession();
app.UseAuthorization();

// MVC Route Configuration
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

// Configure Coravel Scheduler to run our Job Dispatcher based on configurable cron interval
app.Services.UseScheduler(scheduler =>
{
    var config = app.Services.GetRequiredService<IConfiguration>();
    var dispatcherCron = config["BackgroundJobs:DispatcherCron"] ?? "*/5 * * * *";
    scheduler.Schedule<JobDispatcherInvocable>().Cron(dispatcherCron);
});

app.Run();