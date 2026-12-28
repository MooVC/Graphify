namespace Graphify.Console.Complex.Visitors;

using System.Collections.Generic;
using System.Threading;
using Light.GuardClauses;
using static Graphify.Console.Complex.Visitors.ChildrenChild_Resources;

/// <summary>
/// Provides a visitor implementation for processing <see cref="Complex.Graph.Children.Child"/> instances and producing
/// string results.
/// </summary>
internal sealed class ChildrenChild
    : IComplexVisitor<Complex.Graph.Children.Child, string>
{
    /// <summary>
    /// Observes the specified child instance and produces a sequence of string values representing observation results.
    /// </summary>
    /// <param name="instance">The child instance to observe. Cannot be <see langword="null"/>.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the observation operation.</param>
    /// <returns>An asynchronous sequence of strings containing observation results for the specified child instance.</returns>
    public IAsyncEnumerable<string> Observe(Complex.Graph.Children.Child instance, CancellationToken cancellationToken)
    {
        _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

        return ObserveAsync(instance);
    }

    private static async IAsyncEnumerable<string> ObserveAsync(Complex.Graph.Children.Child instance)
    {
        yield return $"Complex.Graph.Children.Child: {instance.Value.Name}";
    }
}