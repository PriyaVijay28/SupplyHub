using Microsoft.Extensions.DependencyInjection;
using SupplyHub.Application.Suppliers;

namespace SupplyHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISupplierService, SupplierService>();
        return services;
    }
}