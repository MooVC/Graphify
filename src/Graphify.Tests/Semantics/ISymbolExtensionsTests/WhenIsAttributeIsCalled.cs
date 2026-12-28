namespace Graphify.Semantics.ISymbolExtensionsTests
{
    using ISymbol = Microsoft.CodeAnalysis.ISymbol;

    public sealed class WhenIsAttributeIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ISymbolExtensions.IsAttribute(null!, "Graphify");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ISymbolExtensions_IsAttribute_Resources.IsAttributeSubjectRequired);
        }

        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNameThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = ISymbolExtensions.IsAttribute(Substitute.For<ISymbol>(), value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("name");
            exception.Message.ShouldStartWith(ISymbolExtensions_IsAttribute_Resources.IsAttributeNameRequired);
        }
    }
}