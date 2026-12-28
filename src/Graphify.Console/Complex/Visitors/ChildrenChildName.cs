namespace Graphify.Console.Complex.Visitors;

using System.Collections.Generic;
using System.Threading;
using Light.GuardClauses;
using static Graphify.Console.Complex.Visitors.ChildrenChildName_Resources;

/// <summary>
/// Visits the complex child name graph node.
/// </summary>
internal sealed class ChildrenChildName
    : IComplexVisitor<Complex.Graph.Children.Child.Name, string>
{
    /// <summary>
    /// Observes a child name value and yields a formatted message.
    /// </summary>
    /// <param name="instance">The graph node instance to observe.</param>
    /// <param name="cancellationToken">The cancellation token for the observation.</param>
    /// <returns>The formatted observation messages.</returns>
    public IAsyncEnumerable<string> Observe(Complex.Graph.Children.Child.Name instance, CancellationToken cancellationToken)
    {
        _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

        return ObserveAsync(instance);
    }

    private static async IAsyncEnumerable<string> ObserveAsync(Complex.Graph.Children.Child.Name instance)
    {
        yield return $"Complex.Graph.Children.Child.Name: {instance.Value}";
    }
}