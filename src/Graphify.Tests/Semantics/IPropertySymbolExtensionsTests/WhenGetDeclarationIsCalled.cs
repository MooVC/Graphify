namespace Graphify.Semantics.IPropertySymbolExtensionsTests
{
    using static Graphify.Semantics.IPropertySymbolExtensions_Resources;

    public sealed class WhenGetDeclarationIsCalled
    {
        [Test]
        public void GivenNullPropertyThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IPropertySymbolExtensions.GetDeclaration(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("property");
            exception.Message.ShouldStartWith(GetDeclarationPropertyRequired);
        }
    }
}