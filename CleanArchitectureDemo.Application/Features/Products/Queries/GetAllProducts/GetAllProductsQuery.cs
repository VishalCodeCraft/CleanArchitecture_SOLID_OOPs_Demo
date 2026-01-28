using CleanArchitectureDemo.Application.DTOs;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Queries.GetAllProducts;

/// <summary>
/// Query for getting all products.
/// 
/// In a production system, you might add:
/// - Pagination (Skip, Take)
/// - Sorting
/// - Filtering
/// - Projection (select specific fields)
/// 
/// These would be additional properties on the query.
/// </summary>
public class GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>
{
}
