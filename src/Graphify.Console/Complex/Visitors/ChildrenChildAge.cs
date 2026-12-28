namespace Graphify.Console.Complex.Visitors;

using System.Collections.Generic;
using System.Threading;
using Light.GuardClauses;
using static Graphify.Console.Complex.Visitors.ChildrenChildAge_Resources;

/// <summary>
/// Visits the complex child age graph node.
/// </summary>
internal sealed class ChildrenChildAge
    : IComplexVisitor<Complex.Graph.Children.Child.Age, string>
{
    /// <summary>
    /// Observes a child age value and yields a formatted message.
    /// </summary>
    /// <param name="instance">The graph node instance to observe.</param>
    /// <param name="cancellationToken">The cancellation token for the observation.</param>
    /// <returns>The formatted observation messages.</returns>
    public IAsyncEnumerable<string> Observe(Complex.Graph.Children.Child.Age instance, CancellationToken cancellationToken)
    {
        _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

        return ObserveAsync(instance);
    }

    private static async IAsyncEnumerable<string> ObserveAsync(Complex.Graph.Children.Child.Age instance)
    {
        yield return $"Complex.Graph.Children.Child.Age: {instance.Value}";
    }
}