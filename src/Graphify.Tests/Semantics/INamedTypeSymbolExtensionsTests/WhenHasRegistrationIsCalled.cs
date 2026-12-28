namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    using static Graphify.Semantics.INamedTypeSymbolExtensions_Resources;

    public sealed class WhenHasRegistrationIsCalled
    {
        [Test]
        public void GivenNullSymbolThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.HasRegistration(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("symbol");
            exception.Message.ShouldStartWith(HasRegistrationSymbolRequired);
        }
    }
}