using AutoMapper;
using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Domain.Entities;
using CleanArchitectureDemo.Domain.Repositories;
using CleanArchitectureDemo.Domain.ValueObjects;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Commands.CreateProduct;

/// <summary>
/// Handler for CreateProductCommand.
/// 
/// CQRS COMMAND HANDLER:
/// - Handles write operations (commands)
/// - Contains the business logic for creating a product
/// - Uses Unit of Work to persist changes
/// 
/// SINGLE RESPONSIBILITY PRINCIPLE:
/// - This handler is responsible ONLY for handling product creation
/// - Each handler has one clear, focused responsibility
/// 
/// DEPENDENCY INVERSION PRINCIPLE:
/// - Depends on abstractions (IUnitOfWork), not concrete implementations
/// - The actual implementation is provided by the Infrastructure layer
/// - This makes the code testable and maintainable
/// 
/// How it works:
/// 1. MediatR receives the command from the controller
/// 2. MediatR routes it to this handler
/// 3. Handler validates input (via FluentValidation)
/// 4. Handler creates domain entity
/// 5. Handler uses repository to persist
/// 6. Handler commits via Unit of Work
/// 7. Handler returns DTO
/// </summary>
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    /// <summary>
    /// Constructor injection of IUnitOfWork and IMapper.
    /// 
    /// DEPENDENCY INVERSION PRINCIPLE:
    /// - We depend on abstractions (IUnitOfWork, IMapper interfaces)
    /// - The concrete implementations are injected at runtime
    /// - This allows for easy testing (can inject mocks)
    /// </summary>
    public CreateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Handles the CreateProductCommand.
    /// 
    /// This method demonstrates:
    /// - How to create domain entities from commands
    /// - How to use Unit of Work pattern
    /// - How to map entities to DTOs
    /// </summary>
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Create the Price value object
        // This demonstrates how value objects are used in the domain
        var price = new Price(request.PriceAmount, request.Currency);

        // Create the Product entity
        // The entity constructor enforces business rules
        var product = new Product(
            request.Name,
            request.Description,
            price,
            request.StockQuantity
        );

        // Add to repository
        // Note: This doesn't save to database yet - that happens in SaveChangesAsync
        _unitOfWork.ProductRepository.Add(product);

        // Commit the transaction
        // This is where the actual database write occurs
        // If this fails, the transaction is rolled back
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Map entity to DTO using AutoMapper
        // AutoMapper uses the MappingProfile configuration we defined
        // The API layer never sees the domain entity directly
        return _mapper.Map<ProductDto>(product);
    }
}
