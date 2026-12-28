namespace Graphify.Syntax.SyntaxNodeExtensionsTests
{
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.CSharp.Syntax;
    using static Graphify.Syntax.SyntaxNodeExtensions_Resources;

    public sealed class WhenGetParentIsCalled
    {
        [Test]
        public void GivenNullSyntaxThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(default!, default, out _);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(GetParentSyntaxRequired);
        }

        [Test]
        public void GivenNullSyntaxWhenParentIsOmittedThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(default!, default);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(GetParentSyntaxRequired);
        }

        [Test]
        public void GivenDefaultContextThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(SyntaxFactory.IdentifierName("Sample"), default, out _);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(GetParentContextInitialized);
        }

        [Test]
        public void GivenDefaultContextWhenParentIsOmittedThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(SyntaxFactory.IdentifierName("Sample"), default);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(GetParentContextInitialized);
        }
    }
}