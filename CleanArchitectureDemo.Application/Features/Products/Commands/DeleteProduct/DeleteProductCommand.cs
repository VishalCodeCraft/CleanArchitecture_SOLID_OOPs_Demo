using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Commands.DeleteProduct;

/// <summary>
/// Command for deleting a product.
/// 
/// Note: Returns a boolean indicating success, not the deleted entity.
/// This is a common pattern for delete operations in CQRS.
/// </summary>
public class DeleteProductCommand : IRequest<bool>
{
    public int Id { get; set; }
}
