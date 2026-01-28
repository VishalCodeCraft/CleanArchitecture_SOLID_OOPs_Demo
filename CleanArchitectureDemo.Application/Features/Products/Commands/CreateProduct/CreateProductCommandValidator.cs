using FluentValidation;

namespace CleanArchitectureDemo.Application.Features.Products.Commands.CreateProduct;

/// <summary>
/// Validator for CreateProductCommand using FluentValidation.
/// 
/// FLUENTVALIDATION:
/// - Provides a fluent, readable way to define validation rules
/// - Separates validation logic from business logic
/// - Can be easily tested in isolation
/// - Supports complex validation scenarios
/// 
/// SINGLE RESPONSIBILITY PRINCIPLE:
/// - This class is responsible ONLY for validating CreateProductCommand
/// - Validation logic is separated from command handling logic
/// 
/// Why validate at the Application layer?
/// - Input validation is an application concern, not a domain concern
/// - Domain layer validates business rules (e.g., price must be positive)
/// - Application layer validates input format and basic constraints
/// - This provides defense in depth - validate early, validate often
/// </summary>
public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(200).WithMessage("Product name must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Product description is required.")
            .MaximumLength(1000).WithMessage("Product description must not exceed 1000 characters.");

        RuleFor(x => x.PriceAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Price amount must be non-negative.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required.")
            .Length(3).WithMessage("Currency must be a 3-character code (e.g., USD, EUR).");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity must be non-negative.");
    }
}
