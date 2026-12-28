namespace Graphify.SourceTests
{
    using MooVC.Syntax;
    using static Graphify.Source_Resources;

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
            exception.Message.ShouldStartWith(ConstructorCodeRequired);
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
            exception.Message.ShouldStartWith(ConstructorHintRequired);
        }
    }
}