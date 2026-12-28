namespace Graphify.Console.NavigatorExtensionsTests
{
    public sealed class WhenHasVisitorsIsCalled
    {
        [Test]
        public void GivenNullProviderThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = NavigatorExtensions.HasVisitors<string>(default!, out _);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("provider");
            exception.Message.ShouldStartWith("A service provider is required for navigation.");
        }
    }
}