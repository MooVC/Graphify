namespace Graphify.Semantics
{
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using static Graphify.Semantics.ISymbolExtensions_IsGraphify_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="ISymbol"/>.
    /// </summary>
    internal static partial class ISymbolExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> represents the Graphify attribute.
        /// </summary>
        /// <param name="subject">
        /// The symbol to check.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="subject"/> is the Graphify attribute, otherwise <see langword="false"/>.
        /// </returns>
        public static bool IsGraphify(this ISymbol subject)
        {
            _ = subject.MustNotBeNull(message: IsGraphifySubjectRequired);

            return subject.IsAttribute(GraphifyAttributeGenerator.Name);
        }
    }
}