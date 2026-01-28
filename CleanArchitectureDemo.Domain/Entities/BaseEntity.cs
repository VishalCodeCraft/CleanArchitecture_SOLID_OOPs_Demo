namespace CleanArchitectureDemo.Domain.Entities;

/// <summary>
/// Base entity class that provides common properties for all domain entities.
/// 
/// This demonstrates the DRY (Don't Repeat Yourself) principle and ensures
/// all entities have a consistent identity mechanism.
/// 
/// In Clean Architecture, entities in the Domain layer should be pure POCOs
/// (Plain Old CLR Objects) with no dependencies on frameworks like EF Core.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Unique identifier for the entity.
    /// Using int for simplicity, but in production you might use Guid for better
    /// distribution and to avoid exposing business information.
    /// </summary>
    public int Id { get; protected set; }

    /// <summary>
    /// Timestamp when the entity was created.
    /// Protected setter ensures immutability - only the entity itself can set this.
    /// </summary>
    public DateTime CreatedAt { get; protected set; }

    /// <summary>
    /// Timestamp when the entity was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; protected set; }

    /// <summary>
    /// Constructor that initializes the CreatedAt timestamp.
    /// This ensures every entity has a creation timestamp.
    /// </summary>
    protected BaseEntity()
    {
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Method to update the UpdatedAt timestamp.
    /// This is a domain behavior - the entity controls its own state changes.
    /// </summary>
    protected void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
