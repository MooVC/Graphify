namespace Graphify.SourceTests
{
    using MooVC.Syntax;

    public sealed class WhenConstructorIsCalled
    {
        [Test]
        public void GivenNullCodeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new Source(null!, "Sample");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("code");
            exception.Message.ShouldStartWith(Source_Resources.ConstructorCodeRequired);
        }

        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankHintThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = new Source(Snippet.Blank, value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("hint");
            exception.Message.ShouldStartWith(Source_Resources.ConstructorHintRequired);
        }
    }
}