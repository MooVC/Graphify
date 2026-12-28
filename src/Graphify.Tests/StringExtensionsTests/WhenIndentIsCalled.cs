namespace Graphify.StringExtensionsTests
{
    using static Graphify.StringExtensions_Resources;

    public sealed class WhenIndentIsCalled
    {
        [Test]
        public void GivenNullInputThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = StringExtensions.Indent(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("input");
            exception.Message.ShouldStartWith(IndentInputRequired);
        }

        [Test]
        public void GivenNegativeSkipThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = string.Empty.Indent(skip: -1);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("skip");
            exception.Message.ShouldStartWith(IndentSkipNonNegative);
        }

        [Test]
        public void GivenNegativeTimesThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = string.Empty.Indent(times: -1);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("times");
            exception.Message.ShouldStartWith(IndentTimesNonNegative);
        }

        [Test]
        public void GivenNullWhitespaceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = string.Empty.Indent(whitespace: default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("whitespace");
            exception.Message.ShouldStartWith(IndentWhitespaceRequired);
        }
    }
}