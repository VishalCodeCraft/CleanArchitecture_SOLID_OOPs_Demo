using CleanArchitectureDemo.Application.DTOs;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Commands.UpdateProduct;

/// <summary>
/// Command for updating an existing product.
/// 
/// This demonstrates how CQRS separates different operations.
/// Update is a different command from Create, even though they might
/// seem similar. This separation allows for:
/// - Different validation rules
/// - Different authorization requirements
/// - Different business logic
/// - Independent evolution
/// </summary>
public class UpdateProductCommand : IRequest<ProductDto>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PriceAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public int StockQuantity { get; set; }
}
