namespace Graphify.Syntax.SnippetExtensionsTests
{
    using static Graphify.Syntax.SnippetExtensions_Resources;

    public sealed class WhenGuardAsyncIsCalled
    {
        [Test]
        public void GivenNullCodeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SnippetExtensions.GuardAsync(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("code");
            exception.Message.ShouldStartWith(GuardAsyncCodeRequired);
        }
    }
}