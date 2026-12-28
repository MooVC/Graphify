namespace Graphify.Syntax.TypeDeclarationSyntaxExtensionsTests
{
    using static Graphify.Syntax.TypeDeclarationSyntaxExtensions_Resources;

    public sealed class WhenIsPartialIsCalled
    {
        [Test]
        public void GivenNullSyntaxThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = TypeDeclarationSyntaxExtensions.IsPartial(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("syntax");
            exception.Message.ShouldStartWith(IsPartialSyntaxRequired);
        }
    }
}