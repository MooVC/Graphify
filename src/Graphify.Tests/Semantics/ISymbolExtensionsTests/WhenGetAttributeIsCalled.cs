namespace Graphify.Semantics.ISymbolExtensionsTests
{
    using static Graphify.Semantics.ISymbolExtensions_Resources;
    using ISymbol = Microsoft.CodeAnalysis.ISymbol;

    public sealed class WhenGetAttributeIsCalled
    {
        [Test]
        public void GivenNullSymbolThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ISymbolExtensions.GetAttribute(default!, "Graphify");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("symbol");
            exception.Message.ShouldStartWith(GetAttributeSymbolRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNameThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = ISymbolExtensions.GetAttribute(Substitute.For<ISymbol>(), value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("name");
            exception.Message.ShouldStartWith(GetAttributeNameRequired);
        }
    }
}