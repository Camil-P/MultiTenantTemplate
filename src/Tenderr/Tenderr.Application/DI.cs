using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Tenderr.Application.Common.Behaviors;
using Tenderr.Application.UserManagement.RegisterUser;

namespace Tenderr.Application;

public static class DI
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(RegisterUserCommandValidator).Assembly);

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DI).Assembly));

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CaptchaValidationBehavior<,>));


        return services;
    }

}