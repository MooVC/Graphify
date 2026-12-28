namespace Graphify.Syntax.StringExtensionsTests
{
    using static Graphify.Syntax.StringExtensions_Resources;

    public sealed class WhenToSymbolIsCalled
    {
        [Test]
        [Arguments("SampleAttribute")]
        [Arguments("global::Example.PayloadAttribute")]
        [Arguments("global::Example.Container<int>.NestedAttribute")]
        public void GivenAttributeSuffixedTypeThenItsSpellingIsPreserved(string spelling)
        {
            // Act
            string result = spelling
                .ToSymbol()
                .ToSnippet(Configuration.Options);

            // Assert
            result.ShouldBe(spelling);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankSpellingThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = StringExtensions.ToSymbol(value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("spelling");
            exception.Message.ShouldStartWith(ToSymbolSpellingRequired);
        }
    }
}