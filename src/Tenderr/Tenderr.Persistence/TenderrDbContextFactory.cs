using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Tenderr.Persistence;

/// <summary>
/// Provides a design-time factory for creating instances of TenderrDbContext.
/// This is necessary for Entity Framework Core migration commands (e.g., Add-Migration, Update-Database)
/// to be able to create a DbContext instance the application's runtime.
/// </summary>
public class TenderrDbContextFactory : IDesignTimeDbContextFactory<TenderrDbContext>
{
    public TenderrDbContext CreateDbContext(string[] args)
    {
        // In a real application, you might load configurations differently,
        // but for design-time, this is a common and straightforward approach.
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "Tenderr.Api"))
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"}.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json or environment variables for design-time operations.");
        }
 
        var optionsBuilder = new DbContextOptionsBuilder<TenderrDbContext>();
        optionsBuilder.UseNpgsql(connectionString, npgsqlOptions =>
        {
            npgsqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorCodesToAdd: null);
            npgsqlOptions.CommandTimeout(30);
            npgsqlOptions.MigrationsAssembly(typeof(TenderrDbContext).Assembly.FullName); // Use current assembly
        });

        // Enable sensitive data logging and information logging for design-time if needed for debugging
        // This can be removed or conditionally compiled for production
        optionsBuilder.EnableSensitiveDataLogging()
                      .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);

        return new TenderrDbContext(optionsBuilder.Options);
    }
}
