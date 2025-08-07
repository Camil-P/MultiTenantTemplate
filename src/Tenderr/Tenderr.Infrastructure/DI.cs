using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Tenderr.Application.Common.Interfaces.Auth;
using Tenderr.Application.Common.Interfaces.Mail;
using Tenderr.Application.Common.Interfaces.Util;
using Tenderr.Infrastructure.Auth;
using Tenderr.Infrastructure.Auth.Options;
using Tenderr.Infrastructure.Auth.Repository;
using Tenderr.Infrastructure.Captcha;
using Tenderr.Infrastructure.Mail;
using Tenderr.Infrastructure.Util;

namespace Tenderr.Infrastructure;

public static class DI
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RecaptchaSettings>(
            configuration.GetSection(RecaptchaSettings.SectionName));
        services.Configure<PostmarkSettings>(
            configuration.GetSection(PostmarkSettings.SectionName));

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IMailService, MailService>();
        services.AddScoped<ICaptchaService, GoogleRecaptchaService>();
        services.AddScoped<ICodeService, CodeService>();
        // Add services to the container.
        services.AddAuthServices(configuration);

        return services;
    }

    private static void AddAuthServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        // JWT Configuration
        var jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
                          ?? throw new InvalidOperationException("JwtSettings not configured.");
        services.AddSingleton(Options.Create(jwtSettings));

        // Create a single instance of TokenValidationParameters
        var tokenValidationParameters = new TokenValidationParameters
        {
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
            ClockSkew = TimeSpan.Zero, // It's good practice to set this to zero
        };

        // Register the instance as a singleton so it can be injected into other services
        services.AddSingleton(tokenValidationParameters);

        // Configure Authentication to use the singleton
        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
                // Use the singleton instance for validation
                options.TokenValidationParameters = tokenValidationParameters)
            .AddGoogle(options =>
            {
                options.ClientId = configuration["Authentication:Google:ClientId"]!;
                options.ClientSecret = configuration["Authentication:Google:ClientSecret"]!;
                options.SaveTokens = true;
            });
    }
}
