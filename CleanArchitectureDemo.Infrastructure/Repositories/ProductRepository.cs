using CleanArchitectureDemo.Domain.Entities;
using CleanArchitectureDemo.Domain.Repositories;
using CleanArchitectureDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureDemo.Infrastructure.Repositories;

/// <summary>
/// Implementation of IProductRepository using Entity Framework Core.
/// 
/// REPOSITORY PATTERN IMPLEMENTATION:
/// - This class implements the interface defined in the Domain layer
/// - It provides concrete data access logic
/// - It uses EF Core to interact with the database
/// 
/// DEPENDENCY INVERSION PRINCIPLE:
/// - Domain layer defines the contract (IProductRepository)
/// - Infrastructure layer implements it (ProductRepository)
/// - Application layer depends on the interface, not the implementation
/// 
/// SINGLE RESPONSIBILITY PRINCIPLE:
/// - This class is responsible ONLY for Product data access
/// - It doesn't contain business logic
/// - It doesn't handle transactions (that's Unit of Work's job)
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Constructor that receives the DbContext.
    /// 
    /// The DbContext is injected, not created here.
    /// This follows Dependency Injection principles.
    /// </summary>
    public ProductRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Product>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Where(p => p.Name.Contains(name))
            .ToListAsync(cancellationToken);
    }

    public void Add(Product product)
    {
        // Add to the change tracker
        // The actual database insert happens when SaveChanges is called
        _context.Products.Add(product);
    }

    public void Update(Product product)
    {
        // In EF Core, entities are tracked automatically
        // If the entity is already tracked, this is a no-op
        // If not tracked, this marks it as modified
        _context.Products.Update(product);
    }

    public void Remove(Product product)
    {
        // Mark for deletion
        // The actual database delete happens when SaveChanges is called
        _context.Products.Remove(product);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AnyAsync(p => p.Id == id, cancellationToken);
    }
}
