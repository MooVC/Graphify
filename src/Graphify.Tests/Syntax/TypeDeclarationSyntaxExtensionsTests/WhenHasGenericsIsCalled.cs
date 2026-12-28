namespace Graphify.Syntax.TypeDeclarationSyntaxExtensionsTests
{
    using static Graphify.Syntax.TypeDeclarationSyntaxExtensions_Resources;

    public sealed class WhenHasGenericsIsCalled
    {
        [Test]
        public void GivenNullSyntaxThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = TypeDeclarationSyntaxExtensions.HasGenerics(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(HasGenericsSyntaxRequired);
        }
    }
}