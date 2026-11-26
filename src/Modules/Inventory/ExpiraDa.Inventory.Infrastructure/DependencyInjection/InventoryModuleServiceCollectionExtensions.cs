using ExpiraDa.Inventory.Application;
using ExpiraDa.Inventory.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpiraDa.Inventory.Infrastructure.DependencyInjection;

/// <summary>Registers services owned by the Inventory module.</summary>
public static class InventoryModuleServiceCollectionExtensions
{
    /// <summary>Adds Inventory module services and its isolated PostgreSQL context.</summary>
    /// <param name="services">The application service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection for chaining.</returns>
    /// <exception cref="InvalidOperationException">The default database connection string is missing.</exception>
    public static IServiceCollection AddInventoryModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<InventoryDbContext>(options => options.UseNpgsql(connectionString));
        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(InventoryApplicationMarker).Assembly));
        return services;
    }
}
