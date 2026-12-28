namespace Graphify.Semantics
{
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using static Graphify.Names;
    using static Graphify.Semantics.INamedTypeSymbolExtensions_HasContract_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        private const int ExpectedArityForContract = 0;

        /// <summary>
        /// Determines whether the specified type symbol has an associated contract for the navigator in its containing namespace.
        /// </summary>
        public static bool HasContract(this INamedTypeSymbol symbol)
        {
            _ = symbol.MustNotBeNull(message: HasContractSymbolRequired);

            string contract = GetNavigatorContractName(symbol.Name);

            return symbol.ContainingNamespace
                .GetTypeMembers()
                .Any(type =>
                    type.Arity == ExpectedArityForContract &&
                    type.Name == contract);
        }
    }
}