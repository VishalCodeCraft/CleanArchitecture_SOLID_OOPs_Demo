using CleanArchitectureDemo.Domain.Repositories;
using CleanArchitectureDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace CleanArchitectureDemo.Infrastructure.Repositories;

/// <summary>
/// Implementation of IUnitOfWork using Entity Framework Core.
/// 
/// UNIT OF WORK PATTERN IMPLEMENTATION:
/// - Coordinates multiple repositories
/// - Manages database transactions
/// - Ensures all changes are committed atomically
/// 
/// How it works:
/// 1. Multiple repositories share the same DbContext
/// 2. All repository operations are staged in memory
/// 3. When SaveChangesAsync is called, all changes are committed in one transaction
/// 4. If any operation fails, the entire transaction is rolled back
/// 
/// BENEFITS:
/// - Data consistency: All or nothing
/// - Performance: Single database round trip for multiple operations
/// - Simplicity: Don't need to manage transactions manually
/// 
/// DEPENDENCY INVERSION PRINCIPLE:
/// - Implements the interface defined in Domain layer
/// - Application layer depends on IUnitOfWork, not this class
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;
    private IProductRepository? _productRepository;

    /// <summary>
    /// Constructor that receives the DbContext.
    /// 
    /// The DbContext is shared across all repositories in this unit of work.
    /// This ensures they all participate in the same transaction.
    /// </summary>
    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Lazy initialization of ProductRepository.
    /// 
    /// This ensures the repository is created only when needed
    /// and shares the same DbContext instance.
    /// </summary>
    public IProductRepository ProductRepository
    {
        get
        {
            _productRepository ??= new ProductRepository(_context);
            return _productRepository;
        }
    }

    /// <summary>
    /// Saves all changes made in this unit of work.
    /// 
    /// This is where the actual database transaction occurs.
    /// All repository operations before this call are staged in memory.
    /// 
    /// If an exception occurs, the transaction is automatically rolled back.
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // SaveChangesAsync will commit all pending changes
            // If there's an active transaction, it will be committed
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            // If save fails, rollback the transaction
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    /// <summary>
    /// Begins a new database transaction.
    /// 
    /// This allows for explicit transaction management when needed.
    /// For simple operations, SaveChangesAsync is sufficient.
    /// </summary>
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("A transaction is already in progress.");
        }

        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    /// <summary>
    /// Commits the current transaction.
    /// 
    /// This should be called after SaveChangesAsync when using explicit transactions.
    /// </summary>
    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No transaction to commit.");
        }

        try
        {
            await _transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// Rolls back the current transaction.
    /// 
    /// This undoes all changes made in the current transaction.
    /// </summary>
    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// Disposes the unit of work and underlying resources.
    /// 
    /// This ensures proper cleanup of database connections and transactions.
    /// </summary>
    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
