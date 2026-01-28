using FluentValidation;
using MediatR;

namespace CleanArchitectureDemo.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline behavior for automatic validation.
/// 
/// PIPELINE BEHAVIORS:
/// - Allow you to add cross-cutting concerns (logging, validation, caching, etc.)
/// - Execute before or after the handler
/// - Can short-circuit the pipeline (e.g., if validation fails)
/// 
/// This behavior automatically validates all requests that have validators.
/// 
/// OPEN/CLOSED PRINCIPLE:
/// - We can add new behaviors without modifying existing handlers
/// - Each behavior has a single responsibility
/// 
/// How it works:
/// 1. MediatR receives a request
/// 2. This behavior intercepts the request
/// 3. It finds the validator for the request type
/// 4. If validation fails, it throws an exception
/// 5. If validation passes, it continues to the handler
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // If there are no validators for this request type, proceed to handler
        if (!_validators.Any())
        {
            return await next();
        }

        // Create a validation context
        var context = new ValidationContext<TRequest>(request);

        // Run all validators
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        // Check if any validation failed
        var failures = validationResults
            .Where(r => r.Errors.Any())
            .SelectMany(r => r.Errors)
            .ToList();

        if (failures.Any())
        {
            // Throw a validation exception with all errors
            throw new ValidationException(failures);
        }

        // If validation passed, continue to the handler
        return await next();
    }
}
