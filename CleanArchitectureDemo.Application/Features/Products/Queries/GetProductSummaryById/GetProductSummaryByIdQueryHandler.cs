using AutoMapper;
using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Domain.Repositories;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Queries.GetProductSummaryById;

/// <summary>
/// Handler for GetProductSummaryByIdQuery.
/// Returns a subset of fields for a single product.
/// </summary>
public class GetProductSummaryByIdQueryHandler : IRequestHandler<GetProductSummaryByIdQuery, ProductSummaryDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProductSummaryByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<ProductSummaryDto?> Handle(GetProductSummaryByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.ProductRepository.GetByIdAsync(request.Id, cancellationToken);
        if (product == null)
        {
            return null;
        }

        return _mapper.Map<ProductSummaryDto>(product);
    }
}
