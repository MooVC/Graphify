namespace Graphify.Syntax.TypeDeclarationSyntaxExtensionsTests
{
    public sealed class WhenIsPartialIsCalled
    {
        [Test]
        public void GivenNullSyntaxThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = TypeDeclarationSyntaxExtensions.IsPartial(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(TypeDeclarationSyntaxExtensions_IsPartial_Resources.IsPartialSyntaxRequired);
        }
    }
}