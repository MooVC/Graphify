namespace Graphify.Console.Complex.Visitors;

using System.Collections.Generic;
using Light.GuardClauses;
using static Graphify.Console.Complex.Visitors.Children_Resources;

/// <summary>
/// Provides a visitor implementation for processing instances of Complex.Graph.Children and producing string results.
/// </summary>
internal sealed class Children
    : IComplexVisitor<Complex.Graph.Children, string>
{
    /// <summary>
    /// Observes the specified graph children instance and produces a sequence of string values asynchronously.
    /// </summary>
    /// <param name="instance">The graph children instance to observe.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous observation operation.</param>
    /// <returns>An asynchronous sequence of strings representing observed values from the specified instance.</returns>
    public IAsyncEnumerable<string> Observe(Complex.Graph.Children instance, CancellationToken cancellationToken)
    {
        _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

        return ObserveAsync(instance);
    }

    private static async IAsyncEnumerable<string> ObserveAsync(Complex.Graph.Children instance)
    {
        yield return $"Complex.Graph.Children: {instance.Value.Length}";
    }
}