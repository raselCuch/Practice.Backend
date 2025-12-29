using Microsoft.Extensions.DependencyInjection;
using Practice.Application.Common.Security;
using Practice.Application.Auth.Register;

namespace Practice.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddSingleton<PasswordHasher>();

        services.AddScoped<RegisterUserCommandHandler>();

        return services;
    }
}
