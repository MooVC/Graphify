namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    public sealed class WhenHasGraphifyIsCalled
    {
        [Test]
        public void GivenNullSymbolThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.HasGraphify(null!, out _, out _);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("symbol");
            exception.Message.ShouldStartWith(INamedTypeSymbolExtensions_HasGraphify_Resources.HasGraphifySymbolRequired);
        }
    }
}