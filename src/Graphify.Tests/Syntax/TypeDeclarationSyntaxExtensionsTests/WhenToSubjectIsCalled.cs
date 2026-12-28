namespace Graphify.Syntax.TypeDeclarationSyntaxExtensionsTests
{
    using Microsoft.CodeAnalysis.CSharp;

    public sealed class WhenToSubjectIsCalled
    {
        [Test]
        public void GivenNullSyntaxThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = TypeDeclarationSyntaxExtensions.ToSubject(null!, null!, CancellationToken.None);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(TypeDeclarationSyntaxExtensions_ToSubject_Resources.ToSubjectSyntaxRequired);
        }

        [Test]
        public void GivenNullCompilationThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = TypeDeclarationSyntaxExtensions.ToSubject(SyntaxFactory.ClassDeclaration("Sample"), null!, CancellationToken.None);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("compilation");
            exception.Message.ShouldStartWith(TypeDeclarationSyntaxExtensions_ToSubject_Resources.ToSubjectCompilationRequired);
        }
    }
}