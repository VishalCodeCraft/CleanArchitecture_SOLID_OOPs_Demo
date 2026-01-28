namespace CleanArchitectureDemo.Domain.ValueObjects;

/// <summary>
/// Value Object representing a monetary price.
/// 
/// VALUE OBJECTS in Domain-Driven Design:
/// - Have no identity (unlike entities)
/// - Are immutable (once created, cannot be changed)
/// - Are compared by value, not by reference
/// - Represent a concept that is defined entirely by its attributes
/// 
/// Why use Value Objects?
/// - Encapsulation: Business rules about prices (e.g., must be positive) are enforced here
/// - Type Safety: Prevents mixing up different types of values (e.g., price vs. quantity)
/// - Self-Documenting: Makes the code more expressive
/// - Single Responsibility: Price-related logic is in one place
/// </summary>
public class Price : IEquatable<Price>
{
    /// <summary>
    /// The amount of money. Using decimal for precise financial calculations.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Currency code (e.g., "USD", "EUR"). Using string for simplicity.
    /// In production, you might use an enum or a more sophisticated currency type.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Constructor that enforces business rules.
    /// 
    /// This demonstrates the Single Responsibility Principle:
    /// - The Price value object is responsible for ensuring price validity
    /// - Business rules are encapsulated here, not scattered across the codebase
    /// </summary>
    /// <param name="amount">The price amount</param>
    /// <param name="currency">The currency code</param>
    /// <exception cref="ArgumentException">Thrown when business rules are violated</exception>
    public Price(decimal amount, string currency = "USD")
    {
        // Business Rule: Price must be non-negative
        if (amount < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(amount));

        // Business Rule: Currency must be provided
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be null or empty.", nameof(currency));

        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Value objects are compared by their values, not by reference.
    /// This is a key characteristic of value objects.
    /// </summary>
    public bool Equals(Price? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Amount == other.Amount && Currency == other.Currency;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Price);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Amount, Currency);
    }

    /// <summary>
    /// Operator overload for equality comparison.
    /// Makes the code more readable and intuitive.
    /// </summary>
    public static bool operator ==(Price? left, Price? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(Price? left, Price? right)
    {
        return !(left == right);
    }

    /// <summary>
    /// String representation for debugging and logging.
    /// </summary>
    public override string ToString()
    {
        return $"{Currency} {Amount:F2}";
    }
}
