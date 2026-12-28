namespace Graphify.Semantics.ISymbolExtensionsTests
{
    using ISymbol = Microsoft.CodeAnalysis.ISymbol;

    public sealed class WhenHasAttributeIsCalled
    {
        [Test]
        public void GivenNullSymbolThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ISymbolExtensions.HasAttribute(null!, "Graphify");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("symbol");
            exception.Message.ShouldStartWith(ISymbolExtensions_HasAttribute_Resources.HasAttributeSymbolRequired);
        }

        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNameThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = ISymbolExtensions.HasAttribute(Substitute.For<ISymbol>(), value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("name");
            exception.Message.ShouldStartWith(ISymbolExtensions_HasAttribute_Resources.HasAttributeNameRequired);
        }
    }
}