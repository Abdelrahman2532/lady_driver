using LadyDriver.Auth.Application.Interfaces;
using LadyDriver.Auth.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LadyDriver.Auth.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IJwtService, JwtService>();

        services.AddScoped<IOtpGenerator, OtpGenerator>();

        services.AddScoped<IWhatsAppService, FakeWhatsAppService>();

        services.AddScoped<IPasswordHasher, PasswordHasher>();

        return services;
    }
}