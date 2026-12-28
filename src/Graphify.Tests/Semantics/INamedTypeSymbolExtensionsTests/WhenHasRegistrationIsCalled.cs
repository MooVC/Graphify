namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    public sealed class WhenHasRegistrationIsCalled
    {
        [Test]
        public void GivenNullSymbolThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.HasRegistration(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("symbol");
            exception.Message.ShouldStartWith(INamedTypeSymbolExtensions_HasRegistration_Resources.HasRegistrationSymbolRequired);
        }
    }
}