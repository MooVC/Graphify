namespace Graphify.Syntax.TypeDeclarationSyntaxExtensionsTests
{
    public sealed class WhenHasGenericsIsCalled
    {
        [Test]
        public void GivenNullSyntaxThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = TypeDeclarationSyntaxExtensions.HasGenerics(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(TypeDeclarationSyntaxExtensions_HasGenerics_Resources.HasGenericsSyntaxRequired);
        }
    }
}