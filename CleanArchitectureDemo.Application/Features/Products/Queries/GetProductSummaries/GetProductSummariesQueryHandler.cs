using AutoMapper;
using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Domain.Repositories;
using MediatR;

namespace CleanArchitectureDemo.Application.Features.Products.Queries.GetProductSummaries;

/// <summary>
/// Handler for GetProductSummariesQuery.
/// Returns a lightweight projection to avoid over-fetching when full details are not required.
/// </summary>
public class GetProductSummariesQueryHandler : IRequestHandler<GetProductSummariesQuery, IEnumerable<ProductSummaryDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProductSummariesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<IEnumerable<ProductSummaryDto>> Handle(GetProductSummariesQuery request, CancellationToken cancellationToken)
    {
        var products = await _unitOfWork.ProductRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<ProductSummaryDto>>(products);
    }
}
