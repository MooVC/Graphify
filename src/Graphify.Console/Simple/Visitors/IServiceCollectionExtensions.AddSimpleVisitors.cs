namespace Graphify.Console.Simple.Visitors;

using Light.GuardClauses;
using Microsoft.Extensions.DependencyInjection;
using static Graphify.Console.Simple.Visitors.IServiceCollectionExtensions_AddSimpleVisitors_Resources;

/// <summary>
/// Provides dependency injection registrations for simple visitors.
/// </summary>
public static partial class IServiceCollectionExtensions
{
    /// <summary>
    /// Registers the simple visitors in the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection to update.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddSimpleVisitors(this IServiceCollection services)
    {
        _ = services.MustNotBeNull(message: AddSimpleVisitorsServicesRequired);

        return services
            .AddSingleton<ISimpleVisitor<Simple.Graph.Age, string>, Age>()
            .AddSingleton<ISimpleVisitor<Simple.Graph.IsAdult, string>, IsAdult>()
            .AddSingleton<ISimpleVisitor<Simple.Graph.Name, string>, Name>()
            .AddSingleton<ISimpleVisitor<Simple.Graph.Name.Length, string>, NameLength>();
    }
}