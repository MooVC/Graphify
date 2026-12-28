namespace Graphify.StringExtensionsTests
{
    public sealed class WhenIndentIsCalled
    {
        [Test]
        public void GivenNullInputThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = StringExtensions.Indent(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("input");
            exception.Message.ShouldStartWith(StringExtensions_Indent_Resources.IndentInputRequired);
        }

        [Test]
        public void GivenNegativeSkipThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = string.Empty.Indent(skip: -1);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("skip");
            exception.Message.ShouldStartWith(StringExtensions_Indent_Resources.IndentSkipNonNegative);
        }

        [Test]
        public void GivenNegativeTimesThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = string.Empty.Indent(times: -1);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("times");
            exception.Message.ShouldStartWith(StringExtensions_Indent_Resources.IndentTimesNonNegative);
        }

        [Test]
        public void GivenNullWhitespaceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = string.Empty.Indent(whitespace: null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("whitespace");
            exception.Message.ShouldStartWith(StringExtensions_Indent_Resources.IndentWhitespaceRequired);
        }
    }
}