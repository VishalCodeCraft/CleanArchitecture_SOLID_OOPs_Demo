using CleanArchitectureDemo.Domain.Repositories;
using CleanArchitectureDemo.Infrastructure.Data;
using CleanArchitectureDemo.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureDemo.Infrastructure;

/// <summary>
/// Extension class for configuring Infrastructure layer dependencies.
/// 
/// This follows the Dependency Injection pattern and keeps all
/// Infrastructure layer configuration in one place.
/// 
/// This is called from the API layer's Program.cs.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers all Infrastructure layer services.
    /// 
    /// This includes:
    /// - Entity Framework Core DbContext
    /// - Repository implementations
    /// - Unit of Work implementation
    /// 
    /// DEPENDENCY INVERSION PRINCIPLE:
    /// - Registers concrete implementations of interfaces defined in Domain layer
    /// - Application layer depends on interfaces, not these concrete classes
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext
        // Using SQLite for simplicity, but this can be easily changed to SQL Server, PostgreSQL, etc.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection") 
                ?? "Data Source=CleanArchitectureDemo.db",
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
            ));

        // Register repositories
        // Using Scoped lifetime because repositories depend on DbContext which is Scoped
        // Scoped means one instance per HTTP request
        services.AddScoped<IProductRepository, ProductRepository>();

        // Register Unit of Work
        // Also Scoped to match repository lifetime
        // All repositories in a request share the same Unit of Work instance
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
