using AutoMapper;
using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Domain.Repositories;
using CleanArchitectureDemo.Domain.ValueObjects;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Commands.UpdateProduct;

/// <summary>
/// Handler for UpdateProductCommand.
/// 
/// This demonstrates:
/// - How to update domain entities
/// - How domain entities control their own state changes
/// - Error handling when entity is not found
/// </summary>
public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        // Retrieve the existing product
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            throw new KeyNotFoundException($"Product with ID {request.Id} was not found.");
        }

        // Update using domain entity methods
        // This demonstrates encapsulation - the entity controls how it changes
        product.UpdateName(request.Name);
        product.UpdateDescription(request.Description);
        
        var price = new Price(request.PriceAmount, request.Currency);
        product.UpdatePrice(price);
        
        product.UpdateStockQuantity(request.StockQuantity);

        // Mark as updated in repository (explicit for clarity, EF Core tracks automatically)
        _unitOfWork.ProductRepository.Update(product);

        // Commit changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Map entity to DTO using AutoMapper
        return _mapper.Map<ProductDto>(product);
    }
}
