namespace CleanArchitectureDemo.Application.DTOs;

/// <summary>
/// Data Transfer Object (DTO) for Product.
/// 
/// DTOs are used to transfer data between layers without exposing domain entities.
/// 
/// Why use DTOs?
/// - Separation of Concerns: API layer doesn't need to know about domain entities
/// - Security: Can hide sensitive or internal properties
/// - Versioning: Can evolve DTOs independently of domain entities
/// - Performance: Can include only necessary data, reducing payload size
/// - Flexibility: Can combine data from multiple entities or add computed properties
/// 
/// This demonstrates the Single Responsibility Principle:
/// - Domain entities represent business concepts
/// - DTOs represent data contracts for API consumers
/// </summary>
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PriceAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
