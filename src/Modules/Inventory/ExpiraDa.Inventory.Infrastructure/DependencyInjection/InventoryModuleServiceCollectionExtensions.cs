using ExpiraDa.Inventory.Application;
using ExpiraDa.Inventory.Application.Abstractions;
using ExpiraDa.Inventory.Domain.Containers;
using ExpiraDa.Inventory.Infrastructure.Persistence;
using ExpiraDa.Inventory.Infrastructure.Integration;
using ExpiraDa.Shared.Kernel.Contracts;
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
        services.AddScoped<IInventoryContainerRepository, InventoryContainerRepository>();
        services.AddScoped<IInventoryUnitOfWork, InventoryUnitOfWork>();
        services.AddScoped<IExpirationItemsProvider, InventoryExpirationItemsProvider>();
        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(InventoryApplicationMarker).Assembly));
        return services;
    }

    /// <summary>Applies pending Inventory module migrations.</summary>
    /// <param name="services">The application service provider.</param>
    /// <param name="cancellationToken">A token that cancels the operation.</param>
    public static async Task MigrateInventoryDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
