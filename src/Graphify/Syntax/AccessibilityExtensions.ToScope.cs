namespace Graphify.Syntax
{
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using MooVC.Syntax.CSharp;
    using static Graphify.Syntax.AccessibilityExtensions_ToScope_Resources;

    internal static partial class AccessibilityExtensions
    {
        public static Scopes ToScope(this Accessibility accessibility)
        {
            _ = accessibility.MustBeValidEnumValue(message: ToScopeAccessibilityInvalid);

            return accessibility == Accessibility.Internal ? Scopes.Internal : Scopes.Public;
        }
    }
}