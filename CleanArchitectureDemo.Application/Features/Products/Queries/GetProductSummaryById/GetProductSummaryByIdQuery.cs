using CleanArchitectureDemo.Application.DTOs;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Queries.GetProductSummaryById;

/// <summary>
/// Query for retrieving a single product with only summary fields.
/// </summary>
public class GetProductSummaryByIdQuery : IRequest<ProductSummaryDto?>
{
    public int Id { get; set; }
}
