using LadyDriver.Auth.Application.Interfaces;
using LadyDriver.Auth.Persistence.Context;
using LadyDriver.Auth.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LadyDriver.Auth.Persistence.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IOtpRepository, OtpRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IDriverRepository, DriverRepository>();

        return services;
    }
}