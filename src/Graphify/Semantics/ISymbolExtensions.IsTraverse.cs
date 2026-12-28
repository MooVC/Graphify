namespace Graphify.Semantics
{
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using static Graphify.Semantics.ISymbolExtensions_Resources;

    internal static partial class ISymbolExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> represents the Traverse attribute.
        /// </summary>
        /// <param name="subject">
        /// The symbol to check.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="subject"/> is the Traverse attribute, otherwise <see langword="false"/>.
        /// </returns>
        public static bool IsTraverse(this ISymbol subject)
        {
            _ = subject.MustNotBeNull(message: IsTraverseSubjectRequired);

            return subject.IsAttribute(TraverseAttributeGenerator.Name);
        }
    }
}