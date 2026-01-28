using CleanArchitectureDemo.Domain.ValueObjects;

namespace CleanArchitectureDemo.Domain.Entities;

/// <summary>
/// Product entity - our Aggregate Root.
///
/// AGGREGATE ROOT in Domain-Driven Design:
/// - An aggregate is a cluster of domain objects (entities and value objects)
///   that are treated as a single unit
/// - The aggregate root is the only entry point to the aggregate
/// - External objects can only hold references to the aggregate root, not to internal entities
/// - This ensures consistency and enforces business invariants
///
/// Why Product is an Aggregate Root:
/// - It's the main entity that other parts of the system interact with
/// - It encapsulates business rules about products
/// - It controls access to its internal state
///
/// SOLID Principles demonstrated:
/// - Single Responsibility: Product is responsible for product-related business logic
/// - Open/Closed: Can be extended without modification (e.g., add new product types)
/// - Dependency Inversion: Depends on abstractions (Price value object), not concrete implementations
/// </summary>
public class Product : BaseEntity
{
    /// <summary>
    /// Product name. Private setter ensures encapsulation - only the entity can modify it.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Product description.
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// Product price as a Value Object.
    /// Using a value object instead of a simple decimal provides:
    /// - Type safety
    /// - Encapsulation of price-related business rules
    /// - Better expressiveness
    /// </summary>
    public Price Price { get; private set; }

    /// <summary>
    /// Stock quantity available. This is a business concept that belongs in the domain.
    /// </summary>
    public int StockQuantity { get; private set; }

    /// <summary>
    /// Private parameterless constructor for EF Core.
    /// EF Core needs this for materialization, but we don't want it used in business logic.
    /// </summary>
    private Product()
    {
        // EF Core requires a parameterless constructor
        // Initialize with default values that will be replaced by EF Core
        Name = string.Empty;
        Description = string.Empty;
        Price = new Price(0);
    }

    /// <summary>
    /// Public constructor for creating new products.
    ///
    /// This constructor enforces business rules at the point of creation.
    /// The entity is responsible for its own validity - this is a key DDD principle.
    /// </summary>
    /// <param name="name">Product name</param>
    /// <param name="description">Product description</param>
    /// <param name="price">Product price</param>
    /// <param name="stockQuantity">Initial stock quantity</param>
    /// <exception cref="ArgumentException">Thrown when business rules are violated</exception>
    public Product(string name, string description, Price price, int stockQuantity = 0)
    {
        // Business Rule: Name is required
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be null or empty.", nameof(name));

        // Business Rule: Description is required
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException(
                "Product description cannot be null or empty.",
                nameof(description)
            );

        // Business Rule: Price must be provided (Price value object already validates amount)
        if (price == null)
            throw new ArgumentNullException(nameof(price));

        // Business Rule: Stock quantity cannot be negative
        if (stockQuantity < 0)
            throw new ArgumentException(
                "Stock quantity cannot be negative.",
                nameof(stockQuantity)
            );

        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
    }

    /// <summary>
    /// Updates the product name.
    ///
    /// This method demonstrates encapsulation - the entity controls how its state changes.
    /// Business rules are enforced here, not in application services or controllers.
    /// </summary>
    /// <param name="newName">The new product name</param>
    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Product name cannot be null or empty.", nameof(newName));

        Name = newName;
        MarkAsUpdated();
    }

    /// <summary>
    /// Updates the product description.
    /// </summary>
    /// <param name="newDescription">The new product description</param>
    public void UpdateDescription(string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newDescription))
            throw new ArgumentException(
                "Product description cannot be null or empty.",
                nameof(newDescription)
            );

        Description = newDescription;
        MarkAsUpdated();
    }

    /// <summary>
    /// Updates the product price.
    /// </summary>
    /// <param name="newPrice">The new product price</param>
    public void UpdatePrice(Price newPrice)
    {
        if (newPrice == null)
            throw new ArgumentNullException(nameof(newPrice));

        Price = newPrice;
        MarkAsUpdated();
    }

    /// <summary>
    /// Updates the stock quantity.
    ///
    /// This method could be extended to include business rules like:
    /// - Minimum stock level alerts
    /// - Maximum stock level limits
    /// - Stock movement history
    /// </summary>
    /// <param name="newQuantity">The new stock quantity</param>
    public void UpdateStockQuantity(int newQuantity)
    {
        if (newQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative.", nameof(newQuantity));

        StockQuantity = newQuantity;
        MarkAsUpdated();
    }

    /// <summary>
    /// Reduces stock quantity (e.g., when an order is placed).
    ///
    /// This is a domain behavior - it represents a business operation.
    /// The entity encapsulates the logic for this operation.
    /// </summary>
    /// <param name="quantity">The quantity to reduce</param>
    /// <exception cref="InvalidOperationException">Thrown when insufficient stock</exception>
    public void ReduceStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity to reduce must be positive.", nameof(quantity));

        if (StockQuantity < quantity)
            throw new InvalidOperationException(
                $"Insufficient stock. Available: {StockQuantity}, Requested: {quantity}"
            );

        StockQuantity -= quantity;
        MarkAsUpdated();
    }

    /// <summary>
    /// Increases stock quantity (e.g., when new inventory arrives).
    /// </summary>
    /// <param name="quantity">The quantity to add</param>
    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity to add must be positive.", nameof(quantity));

        StockQuantity += quantity;
        MarkAsUpdated();
    }
}
