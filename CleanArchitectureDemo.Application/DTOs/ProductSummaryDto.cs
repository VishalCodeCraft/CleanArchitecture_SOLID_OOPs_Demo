namespace CleanArchitectureDemo.Application.DTOs;

/// <summary>
/// Lightweight DTO for scenarios where we only need a subset of fields.
///
/// Why a summary DTO?
/// - Performance: Smaller payloads when full details aren't needed
/// - Flexibility: Lets clients choose “just the fields they need”
/// - Clarity: Keeps the contract explicit instead of over-fetching
/// </summary>
public class ProductSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PriceAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public int StockQuantity { get; set; }
}
