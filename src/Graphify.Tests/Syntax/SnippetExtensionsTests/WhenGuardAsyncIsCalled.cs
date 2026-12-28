namespace Graphify.Syntax.SnippetExtensionsTests
{
    public sealed class WhenGuardAsyncIsCalled
    {
        [Test]
        public void GivenNullCodeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SnippetExtensions.GuardAsync(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("code");
            exception.Message.ShouldStartWith(SnippetExtensions_GuardAsync_Resources.GuardAsyncCodeRequired);
        }
    }
}