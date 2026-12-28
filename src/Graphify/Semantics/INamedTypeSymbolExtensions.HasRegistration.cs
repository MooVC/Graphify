namespace Graphify.Semantics
{
    using System.Collections.Immutable;
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using static Graphify.Names;
    using static Graphify.Semantics.INamedTypeSymbolExtensions_Resources;

    internal static partial class INamedTypeSymbolExtensions
    {
        private const int ExpectedParametersForRegistration = 1;

        /// <summary>
        /// Determines whether the specified type symbol has an associated registration extension method for the navigator in its containing namespace.
        /// </summary>
        /// <param name="symbol">The type symbol to check for an associated extension. Cannot be <see langword="null"/>.</param>
        /// <returns>
        /// <see langword="true"/> if an extension with the expected signature exists in the same namespace as the symbol,
        /// otherwise <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// The check considers only the signature of the method, regardless of whether it performs registration.
        /// </remarks>
        public static bool HasRegistration(this INamedTypeSymbol symbol)
        {
            _ = symbol.MustNotBeNull(message: HasRegistrationSymbolRequired);

            string registrationName = string.Concat(RegistrationMethodPrefix, GetNavigatorName(symbol.Name));
            ImmutableArray<INamedTypeSymbol> types = symbol.ContainingNamespace.GetTypeMembers(RegistrationClassName);

            foreach (INamedTypeSymbol type in types)
            {
                if (!type.IsStatic)
                {
                    return false;
                }

                bool hasMatch = type
                                        .GetMembers()
                    .OfType<IMethodSymbol>()
                    .Any(method =>
                        method.Parameters.Length == ExpectedParametersForRegistration &&
                        method.Name == registrationName);

                if (hasMatch)
                {
                    return true;
                }
            }

            return false;
        }
    }
}