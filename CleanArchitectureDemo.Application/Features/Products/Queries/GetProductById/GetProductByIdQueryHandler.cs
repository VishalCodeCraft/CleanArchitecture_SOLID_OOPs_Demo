using AutoMapper;
using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Domain.Repositories;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Queries.GetProductById;

/// <summary>
/// Handler for GetProductByIdQuery.
/// 
/// Query handlers are typically simpler than command handlers because:
/// - They don't modify state
/// - They don't need transaction management
/// - They just retrieve and map data
/// 
/// However, they still benefit from:
/// - Separation of concerns
/// - Testability
/// - Consistency with command handlers
/// </summary>
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProductByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            return null;
        }

        // Map entity to DTO using AutoMapper
        return _mapper.Map<ProductDto>(product);
    }
}
