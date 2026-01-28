using CleanArchitectureDemo.Application.DTOs;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Queries.GetProductSummaries;

/// <summary>
/// Query for retrieving a lightweight list of products (subset of fields).
/// </summary>
public class GetProductSummariesQuery : IRequest<IEnumerable<ProductSummaryDto>>
{
}
