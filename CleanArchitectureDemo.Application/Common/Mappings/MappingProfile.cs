using AutoMapper;
using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Domain.Entities;

namespace CleanArchitectureDemo.Application.Common.Mappings;

/// <summary>
/// AutoMapper profile for mapping between Domain entities and DTOs.
/// 
/// AUTOMAPPER:
/// - Automatically maps properties between objects
/// - Reduces boilerplate mapping code
/// - Handles complex mappings and nested objects
/// - Provides compile-time safety with configuration validation
/// 
/// Why use AutoMapper?
/// - Less code: No need to manually map each property
/// - Maintainability: Changes to entities automatically reflected in mappings
/// - Flexibility: Can customize mappings for specific scenarios
/// - Performance: Compiled mappings are fast
/// 
/// SINGLE RESPONSIBILITY PRINCIPLE:
/// - This class is responsible ONLY for mapping configuration
/// - All mapping logic is centralized here
/// </summary>
public class MappingProfile : Profile
{
    /// <summary>
    /// Constructor that configures all mappings.
    /// 
    /// AutoMapper uses conventions to automatically map properties with the same name.
    /// For properties that need custom mapping (like Price value object), we use MapFrom.
    /// </summary>
    public MappingProfile()
    {
        // Map Product entity to ProductDto
        CreateMap<Product, ProductDto>()
            // Map Price value object properties to flat DTO properties
            .ForMember(dest => dest.PriceAmount, opt => opt.MapFrom(src => src.Price.Amount))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Price.Currency))
            // All other properties (Id, Name, Description, etc.) are mapped automatically
            // because they have the same name in both classes
            .ReverseMap(); // Also allows mapping from DTO to Entity if needed

        // Lightweight mapping for list/summary views
        CreateMap<Product, ProductSummaryDto>()
            .ForMember(dest => dest.PriceAmount, opt => opt.MapFrom(src => src.Price.Amount))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Price.Currency));

        // Note: We could add more mappings here as the system grows
        // Example: CreateMap<Order, OrderDto>();
    }
}
