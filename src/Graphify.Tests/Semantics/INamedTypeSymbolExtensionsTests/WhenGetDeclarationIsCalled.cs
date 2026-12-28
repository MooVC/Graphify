namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    public sealed class WhenGetDeclarationIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.GetDeclaration(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(INamedTypeSymbolExtensions_GetDeclaration_Resources.GetDeclarationSubjectRequired);
        }
    }
}