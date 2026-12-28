namespace Graphify.Console.Complex.Visitors;

using System.Collections.Generic;
using System.Threading;
using Light.GuardClauses;
using static Graphify.Console.Complex.Visitors.Age_Resources;

/// <summary>
/// Represents a visitor that observes changes or events for an Age instance and produces a stream of string results.
/// </summary>
internal sealed class Age
    : IComplexVisitor<Complex.Graph.Age, string>
{
    /// <summary>
    /// Observes changes or events related to the specified Age instance as an asynchronous stream of strings.
    /// </summary>
    /// <param name="instance">The Age instance to observe for changes or events. Cannot be <see langword="null"/>.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the observation operation.</param>
    /// <returns>An asynchronous stream of strings representing observed changes or events for the specified Age instance.</returns>
    public IAsyncEnumerable<string> Observe(Complex.Graph.Age instance, CancellationToken cancellationToken)
    {
        _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

        return ObserveAsync(instance);
    }

    private static async IAsyncEnumerable<string> ObserveAsync(Complex.Graph.Age instance)
    {
        yield return $"Complex.Graph.Age: {instance.Value}";
    }
}