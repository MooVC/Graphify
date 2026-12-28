namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    using static Graphify.Semantics.INamedTypeSymbolExtensions_Resources;

    public sealed class WhenHasGraphifyIsCalled
    {
        [Test]
        public void GivenNullSymbolThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.HasGraphify(default!, out _, out _);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("symbol");
            exception.Message.ShouldStartWith(HasGraphifySymbolRequired);
        }
    }
}