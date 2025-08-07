using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Tenderr.Application.Common.Interfaces.Persistence;
using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Domain.Entities;
using Tenderr.Persistence.Repositories;

namespace Tenderr.Persistence;

public static class DI
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<IEmailVerificationRepository, EmailVerificationRepository>();
        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<TenderrDbContext>());

        services.AddTenderrDbContext(configuration);
        services.AddEfIdentity();

        return services;
    }


    private static void AddTenderrDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<TenderrDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorCodesToAdd: null);
                    npgsqlOptions.CommandTimeout(30);
                    npgsqlOptions.MigrationsAssembly("Tenderr.Persistence");
                })
                .EnableSensitiveDataLogging()
                .LogTo(Console.WriteLine, LogLevel.Information));
    }

    private static void AddEfIdentity(this IServiceCollection services) =>
        services.AddIdentity<User, IdentityRole<Guid>>(options
                =>
            {
                // Configure password requirements
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;

                // Configure user settings
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false; // Set to true if you want email confirmation
            })
            .AddEntityFrameworkStores<TenderrDbContext>()
            .AddDefaultTokenProviders();
}
