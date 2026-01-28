using CleanArchitectureDemo.Domain.Entities;

namespace CleanArchitectureDemo.Domain.Repositories;

/// <summary>
/// Repository interface for Product aggregate root.
/// 
/// REPOSITORY PATTERN:
/// - Provides an abstraction over data access
/// - Hides the complexity of data persistence from domain and application layers
/// - Makes the code more testable (can mock repositories)
/// - Allows switching data access technologies without changing business logic
/// 
/// DEPENDENCY INVERSION PRINCIPLE (SOLID):
/// - High-level modules (Domain, Application) depend on abstractions (this interface)
/// - Low-level modules (Infrastructure) implement the abstraction
/// - Domain layer defines the contract, Infrastructure implements it
/// 
/// INTERFACE SEGREGATION PRINCIPLE (SOLID):
/// - This interface contains only methods related to Product operations
/// - If we had other entities, they would have their own repository interfaces
/// - Clients (Application layer) only depend on methods they actually use
/// 
/// Why the interface is in the Domain layer:
/// - Domain layer defines what operations are needed (the contract)
/// - Infrastructure layer implements how those operations work (the implementation)
/// - This keeps the Domain layer independent of infrastructure concerns
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Gets a product by its unique identifier.
    /// </summary>
    /// <param name="id">The product ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The product if found, null otherwise</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all products.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of all products</returns>
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets products by name (supports partial matching).
    /// </summary>
    /// <param name="name">The name to search for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of matching products</returns>
    Task<IEnumerable<Product>> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new product to the repository.
    /// Note: The actual persistence happens when Unit of Work commits.
    /// </summary>
    /// <param name="product">The product to add</param>
    void Add(Product product);

    /// <summary>
    /// Updates an existing product in the repository.
    /// Note: In EF Core, updates are tracked automatically, but this method
    /// makes the intent explicit and allows for different implementations.
    /// </summary>
    /// <param name="product">The product to update</param>
    void Update(Product product);

    /// <summary>
    /// Removes a product from the repository.
    /// </summary>
    /// <param name="product">The product to remove</param>
    void Remove(Product product);

    /// <summary>
    /// Checks if a product with the given ID exists.
    /// </summary>
    /// <param name="id">The product ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if exists, false otherwise</returns>
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
