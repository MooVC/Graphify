namespace Graphify.Syntax.SyntaxNodeExtensionsTests
{
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.CSharp.Syntax;

    public sealed class WhenGetParentIsCalled
    {
        [Test]
        public void GivenNullSyntaxThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(null!, default, out _);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(SyntaxNodeExtensions_GetParent_Resources.GetParentSyntaxRequired);
        }

        [Test]
        public void GivenNullSyntaxWhenParentIsOmittedThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(null!, default);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(SyntaxNodeExtensions_GetParent_Resources.GetParentSyntaxRequired);
        }

        [Test]
        public void GivenDefaultContextThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(SyntaxFactory.IdentifierName("Sample"), default, out _);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(SyntaxNodeExtensions_GetParent_Resources.GetParentContextInitialized);
        }

        [Test]
        public void GivenDefaultContextWhenParentIsOmittedThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(SyntaxFactory.IdentifierName("Sample"), default);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(SyntaxNodeExtensions_GetParent_Resources.GetParentContextInitialized);
        }
    }
}