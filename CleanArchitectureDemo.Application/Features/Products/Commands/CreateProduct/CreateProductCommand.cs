using CleanArchitectureDemo.Application.DTOs;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Commands.CreateProduct;

/// <summary>
/// Command for creating a new product.
/// 
/// CQRS PATTERN - COMMAND:
/// - Commands represent intent to change state (write operations)
/// - Commands are named with verbs (Create, Update, Delete)
/// - Commands don't return data (void or minimal response)
/// - Commands are handled by Command Handlers
/// 
/// Why separate Commands from Queries?
/// - Single Responsibility: Each handler has one clear purpose
/// - Scalability: Can scale read and write operations independently
/// - Optimization: Can optimize reads and writes differently
/// - Security: Can apply different authorization rules
/// - Testing: Easier to test isolated operations
/// 
/// This command uses MediatR's IRequest pattern.
/// MediatR acts as an in-process message bus, decoupling the sender (controller)
/// from the handler (business logic).
/// </summary>
public class CreateProductCommand : IRequest<ProductDto>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PriceAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public int StockQuantity { get; set; }
}
