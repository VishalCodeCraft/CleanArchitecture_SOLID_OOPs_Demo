using CleanArchitectureDemo.Application.DTOs;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Queries.GetProductById;

/// <summary>
/// Query for getting a product by ID.
/// 
/// CQRS PATTERN - QUERY:
/// - Queries represent read operations (no state changes)
/// - Queries are named with nouns or "Get" verbs
/// - Queries return data
/// - Queries are handled by Query Handlers
/// 
/// Why separate Queries from Commands?
/// - Can optimize reads independently (e.g., use read replicas, caching)
/// - Can have different data models for reads (e.g., denormalized views)
/// - Can scale read and write operations separately
/// - Clearer intent - queries don't modify state
/// </summary>
public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public int Id { get; set; }
}
