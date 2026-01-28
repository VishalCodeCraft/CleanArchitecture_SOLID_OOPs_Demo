using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureDemo.Application;

/// <summary>
/// Extension class for configuring Application layer dependencies.
///
/// This follows the Dependency Injection pattern and keeps all
/// Application layer configuration in one place.
///
/// This is called from the API layer's Program.cs or Startup.cs.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers all Application layer services.
    ///
    /// This includes:
    /// - MediatR (for CQRS)
    /// - FluentValidation (for input validation)
    ///
    /// SINGLE RESPONSIBILITY PRINCIPLE:
    /// - This class is responsible ONLY for Application layer DI configuration
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Get the assembly containing the Application layer
        var assembly = Assembly.GetExecutingAssembly();

        // Register MediatR
        // This scans the assembly for IRequestHandler and INotificationHandler implementations
        // and registers them automatically
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // Register AutoMapper
        // This scans the assembly for Profile implementations and registers them
        // AutoMapper will automatically discover and use MappingProfile
        services.AddAutoMapper(assembly);

        // Register FluentValidation validators
        // This scans the assembly for AbstractValidator implementations
        // and registers them automatically
        services.AddValidatorsFromAssembly(assembly);

        // Register MediatR pipeline behaviors
        // This registers the ValidationBehavior to automatically validate requests
        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(Common.Behaviors.ValidationBehavior<,>)
        );

        return services;
    }
}
