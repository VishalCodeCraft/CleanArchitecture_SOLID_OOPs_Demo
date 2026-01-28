using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Application.Features.Products.Commands.CreateProduct;
using CleanArchitectureDemo.Application.Features.Products.Commands.DeleteProduct;
using CleanArchitectureDemo.Application.Features.Products.Commands.UpdateProduct;
using CleanArchitectureDemo.Application.Features.Products.Queries.GetAllProducts;
using CleanArchitectureDemo.Application.Features.Products.Queries.GetProductById;
using CleanArchitectureDemo.Application.Features.Products.Queries.GetProductSummaries;
using CleanArchitectureDemo.Application.Features.Products.Queries.GetProductSummaryById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureDemo.API.Controllers;

/// <summary>
/// Products API Controller.
/// 
/// PRESENTATION LAYER RESPONSIBILITY:
/// - Receives HTTP requests
/// - Validates HTTP-specific concerns (routing, status codes)
/// - Delegates business logic to Application layer via MediatR
/// - Returns HTTP responses
/// 
/// SINGLE RESPONSIBILITY PRINCIPLE:
/// - Controllers are responsible ONLY for HTTP concerns
/// - They contain NO business logic
/// - All business logic is in the Application layer
/// 
/// CLEAN ARCHITECTURE:
/// - Controllers depend on MediatR (Application layer)
/// - Controllers don't know about repositories, entities, or database
/// - Controllers work with DTOs, not domain entities
/// 
/// CQRS:
/// - Commands are sent via MediatR for write operations
/// - Queries are sent via MediatR for read operations
/// - MediatR routes them to appropriate handlers
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Constructor that receives IMediator via dependency injection.
    /// 
    /// DEPENDENCY INVERSION PRINCIPLE:
    /// - Controller depends on IMediator abstraction
    /// - MediatR provides the implementation
    /// - This makes the controller testable (can inject a mock)
    /// </summary>
    public ProductsController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    /// <summary>
    /// GET /api/products
    /// Gets all products.
    /// 
    /// This is a query operation - it doesn't modify state.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProducts(CancellationToken cancellationToken)
    {
        var query = new GetAllProductsQuery();
        var products = await _mediator.Send(query, cancellationToken);
        return Ok(products);
    }

    /// <summary>
    /// GET /api/products/summary
    /// Gets a lightweight list of products (selected fields only).
    /// Useful when clients need a grid/list view without full details.
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(IEnumerable<ProductSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProductSummaryDto>>> GetProductSummaries(CancellationToken cancellationToken)
    {
        var query = new GetProductSummariesQuery();
        var products = await _mediator.Send(query, cancellationToken);
        return Ok(products);
    }

    /// <summary>
    /// GET /api/products/{id}
    /// Gets a product by ID.
    /// 
    /// Returns 404 if product not found.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetProductById(int id, CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery { Id = id };
        var product = await _mediator.Send(query, cancellationToken);

        if (product == null)
        {
            return NotFound($"Product with ID {id} was not found.");
        }

        return Ok(product);
    }

    /// <summary>
    /// GET /api/products/{id}/summary
    /// Gets a single product with only selected fields.
    /// Returns 404 if product not found.
    /// </summary>
    [HttpGet("{id}/summary")]
    [ProducesResponseType(typeof(ProductSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductSummaryDto>> GetProductSummaryById(int id, CancellationToken cancellationToken)
    {
        var query = new GetProductSummaryByIdQuery { Id = id };
        var product = await _mediator.Send(query, cancellationToken);

        if (product == null)
        {
            return NotFound($"Product with ID {id} was not found.");
        }

        return Ok(product);
    }

    /// <summary>
    /// POST /api/products
    /// Creates a new product.
    /// 
    /// This is a command operation - it modifies state.
    /// Returns 201 Created with the created product.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDto>> CreateProduct(
        [FromBody] CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        // Validation is handled automatically by FluentValidation via MediatR pipeline
        var product = await _mediator.Send(command, cancellationToken);
        
        return CreatedAtAction(
            nameof(GetProductById),
            new { id = product.Id },
            product);
    }

    /// <summary>
    /// PUT /api/products/{id}
    /// Updates an existing product.
    /// 
    /// Returns 404 if product not found.
    /// Returns 400 if validation fails.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDto>> UpdateProduct(
        int id,
        [FromBody] UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        // Set the ID from the route
        command.Id = id;

        try
        {
            var product = await _mediator.Send(command, cancellationToken);
            return Ok(product);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Product with ID {id} was not found.");
        }
    }

    /// <summary>
    /// DELETE /api/products/{id}
    /// Deletes a product.
    /// 
    /// Returns 404 if product not found.
    /// Returns 204 No Content on success.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProduct(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand { Id = id };
        var deleted = await _mediator.Send(command, cancellationToken);

        if (!deleted)
        {
            return NotFound($"Product with ID {id} was not found.");
        }

        return NoContent();
    }
}
