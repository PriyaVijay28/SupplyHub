using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupplyHub.Infrastructure.Persistence;

namespace SupplyHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<SupplyHubDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("Default")));

        return services;
    }
}
