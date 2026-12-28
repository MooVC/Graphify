namespace Graphify.Semantics
{
    using System.Collections.Immutable;
    using Graphify.Model;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using static Graphify.Names;
    using static Graphify.Semantics.INamedTypeSymbolExtensions_Resources;

    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Maps the required Semantics from the <paramref name="subject"/> and places it within an instance of <see cref="Subject"/>.
        /// </summary>
        /// <param name="subject">
        /// The subject from which the semantics are identified.
        /// </param>
        /// <param name="depth">
        /// The depth configured on the Graphify attribute.
        /// </param>
        /// <param name="mode">
        /// The synchronous or asynchronous traversal mode configured on the Graphify attribute.
        /// </param>
        /// <param name="nesting">
        /// The types that contain <paramref name="subject"/>.
        /// </param>
        /// <param name="hasRegistration">
        /// Indicates whether the assembly containing <paramref name="subject"/> has the references needed for registration.
        /// </param>
        /// <param name="propertyPrefix">
        /// The prefix applied to fixed graph properties.
        /// </param>
        /// <param name="graphName">
        /// The name of the type containing generated graph nodes.
        /// </param>
        /// <returns>
        /// An instance of <see cref="Subject"/> containing the required semantics.
        /// </returns>
        /// <remarks>
        /// If the declaration associated with the type cannot be determined, the method will return <see langword="null" />.
        /// </remarks>
        public static Subject ToSubject(this INamedTypeSymbol subject, byte depth, Modes mode, in ImmutableArray<Nesting> nesting, bool hasRegistration, string propertyPrefix = default, string graphName = default)
        {
            _ = subject.MustNotBeNull(message: ToSubjectSubjectRequired);
            _ = mode.MustBeValidEnumValue(message: ToSubjectModeInvalid);
            _ = nesting.MustNotBeDefault(message: ToSubjectNestingInitialized);
            _ = nesting.MustNotContainNull(message: ToSubjectNestingWithoutNulls);

            string @namespace = subject.ContainingNamespace.IsGlobalNamespace
               ? string.Empty
               : subject.ContainingNamespace.ToDisplayString();

            string declaration = subject.GetDeclaration();

            if (declaration is null)
            {
                return default;
            }

            return new Subject
            {
                Accessibility = subject.DeclaredAccessibility,
                CanRegister = hasRegistration,
                Declaration = subject.GetDeclaration(),
                Depth = depth,
                GraphName = graphName ?? DefaultGraphTypeName,
                HasContract = subject.HasContract(),
                HasRegistration = subject.HasRegistration(),
                Mode = mode,
                Name = subject.Name,
                Namespace = @namespace,
                Nesting = nesting,
                Properties = subject.GetProperties(depth),
                PropertyPrefix = propertyPrefix ?? string.Empty,
                Qualification = subject.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat),
                Type = subject.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            };
        }
    }
}