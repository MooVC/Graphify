namespace Graphify.Syntax.TypeDeclarationSyntaxExtensionsTests
{
    using Microsoft.CodeAnalysis.CSharp;
    using static Graphify.Syntax.TypeDeclarationSyntaxExtensions_Resources;

    public sealed class WhenToSubjectIsCalled
    {
        [Test]
        public void GivenNullSyntaxThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = TypeDeclarationSyntaxExtensions.ToSubject(default!, default!, CancellationToken.None);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(ToSubjectSyntaxRequired);
        }

        [Test]
        public void GivenNullCompilationThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = TypeDeclarationSyntaxExtensions.ToSubject(SyntaxFactory.ClassDeclaration("Sample"), default!, CancellationToken.None);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("compilation");
            exception.Message.ShouldStartWith(ToSubjectCompilationRequired);
        }
    }
}