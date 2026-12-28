namespace Graphify.Semantics.ISymbolExtensionsTests
{
    using static Graphify.Semantics.ISymbolExtensions_Resources;
    using ISymbol = Microsoft.CodeAnalysis.ISymbol;

    public sealed class WhenIsAttributeIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ISymbolExtensions.IsAttribute(default!, "Graphify");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(IsAttributeSubjectRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNameThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = ISymbolExtensions.IsAttribute(Substitute.For<ISymbol>(), value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("name");
            exception.Message.ShouldStartWith(IsAttributeNameRequired);
        }
    }
}