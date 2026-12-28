namespace Graphify.Console.Complex.Visitors;

using System.Collections.Generic;
using System.Threading;
using Light.GuardClauses;
using static Graphify.Console.Complex.Visitors.Name_Resources;

/// <summary>
/// Represents a visitor that operates on <see cref="Complex.Graph.Name"/> instances and produces string results.
/// </summary>
internal sealed class Name
    : IComplexVisitor<Complex.Graph.Name, string>
{
    /// <summary>
    /// Asynchronously observes changes related to the specified graph name and yields updates as they occur.
    /// </summary>
    /// <param name="instance">The graph name instance to observe for changes. Cannot be <see langword="null"/>.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the observation operation.</param>
    /// <returns>An asynchronous stream of strings representing updates related to the specified graph name. The stream completes
    /// when observation ends or is canceled.</returns>
    public IAsyncEnumerable<string> Observe(Complex.Graph.Name instance, CancellationToken cancellationToken)
    {
        _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

        return ObserveAsync(instance);
    }

    private static async IAsyncEnumerable<string> ObserveAsync(Complex.Graph.Name instance)
    {
        yield return $"Complex.Graph.Name: {instance.Value}";
    }
}