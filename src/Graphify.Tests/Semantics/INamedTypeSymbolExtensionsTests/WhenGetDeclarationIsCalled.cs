namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    using static Graphify.Semantics.INamedTypeSymbolExtensions_Resources;

    public sealed class WhenGetDeclarationIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.GetDeclaration(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(GetDeclarationSubjectRequired);
        }
    }
}