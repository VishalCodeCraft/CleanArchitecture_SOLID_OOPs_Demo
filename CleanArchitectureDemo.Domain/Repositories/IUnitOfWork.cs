namespace CleanArchitectureDemo.Domain.Repositories;

/// <summary>
/// Unit of Work pattern interface.
/// 
/// UNIT OF WORK PATTERN:
/// - Manages transactions across multiple repository operations
/// - Ensures data consistency - either all operations succeed or all fail
/// - Provides a single point to commit changes to the database
/// - Reduces the number of database round trips
/// 
/// Why Unit of Work?
/// - Without it, each repository operation would need its own transaction
/// - With it, you can perform multiple operations (e.g., update product, create order, update inventory)
///   and commit them all together atomically
/// - If any operation fails, you can rollback all changes
/// 
/// DEPENDENCY INVERSION PRINCIPLE:
/// - Application layer depends on this abstraction
/// - Infrastructure layer provides the concrete implementation
/// - Allows for easy testing (can mock Unit of Work)
/// 
/// Example usage:
/// ```csharp
/// await _unitOfWork.ProductRepository.AddAsync(product);
/// await _unitOfWork.OrderRepository.AddAsync(order);
/// await _unitOfWork.SaveChangesAsync(); // Single transaction commits both
/// ```
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Gets the Product repository.
    /// In a larger system, you would have multiple repositories here.
    /// </summary>
    IProductRepository ProductRepository { get; }

    /// <summary>
    /// Saves all changes made in this unit of work to the database.
    /// 
    /// This is where the actual database transaction occurs.
    /// All repository operations before this call are staged in memory.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number of entities written to the database</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a new transaction (if the underlying provider supports it).
    /// This allows for explicit transaction management when needed.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commits the current transaction.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the current transaction.
    /// Useful when an error occurs and you want to undo all changes.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
