namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    public sealed class WhenHasContractIsCalled
    {
        [Test]
        public void GivenNullSymbolThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.HasContract(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("symbol");
            exception.Message.ShouldStartWith(INamedTypeSymbolExtensions_HasContract_Resources.HasContractSymbolRequired);
        }
    }
}