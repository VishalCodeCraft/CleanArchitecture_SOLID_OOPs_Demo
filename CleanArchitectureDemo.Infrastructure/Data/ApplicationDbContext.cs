using CleanArchitectureDemo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureDemo.Infrastructure.Data;

/// <summary>
/// Entity Framework Core DbContext.
/// 
/// This is the bridge between our domain entities and the database.
/// 
/// INFRASTRUCTURE LAYER RESPONSIBILITY:
/// - Handles all database-related concerns
/// - Configures entity mappings
/// - Manages database connections
/// - Provides change tracking
/// 
/// DEPENDENCY INVERSION PRINCIPLE:
/// - The DbContext is in the Infrastructure layer
/// - Domain and Application layers don't know about EF Core
/// - They depend on abstractions (repositories, Unit of Work)
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Constructor that accepts DbContextOptions.
    /// This allows dependency injection of connection strings and other options.
    /// </summary>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// DbSet for Products.
    /// 
    /// DbSet represents a table in the database.
    /// We expose Products so that repositories can query and manipulate them.
    /// </summary>
    public DbSet<Product> Products { get; set; }

    /// <summary>
    /// Configures the model when it's being created.
    /// 
    /// This is where we apply entity configurations (mappings, constraints, etc.).
    /// We use the ApplyConfigurationsFromAssembly method to automatically
    /// discover and apply all IEntityTypeConfiguration implementations.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations from the current assembly
        // This keeps configuration separate from the DbContext
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
