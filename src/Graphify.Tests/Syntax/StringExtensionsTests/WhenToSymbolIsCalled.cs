namespace Graphify.Syntax.StringExtensionsTests
{
    public sealed class WhenToSymbolIsCalled
    {
        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankSpellingThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = StringExtensions.ToSymbol(value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("spelling");
            exception.Message.ShouldStartWith(StringExtensions_ToSymbol_Resources.ToSymbolSpellingRequired);
        }
    }
}