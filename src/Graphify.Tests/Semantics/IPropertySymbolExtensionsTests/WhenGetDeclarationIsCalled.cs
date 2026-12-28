namespace Graphify.Semantics.IPropertySymbolExtensionsTests
{
    public sealed class WhenGetDeclarationIsCalled
    {
        [Test]
        public void GivenNullPropertyThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IPropertySymbolExtensions.GetDeclaration(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("property");
            exception.Message.ShouldStartWith(IPropertySymbolExtensions_GetDeclaration_Resources.GetDeclarationPropertyRequired);
        }
    }
}