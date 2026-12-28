namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    using static Graphify.Semantics.INamedTypeSymbolExtensions_Resources;

    public sealed class WhenHasContractIsCalled
    {
        [Test]
        public void GivenNullSymbolThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.HasContract(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("symbol");
            exception.Message.ShouldStartWith(HasContractSymbolRequired);
        }
    }
}