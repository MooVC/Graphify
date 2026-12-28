namespace Graphify.Console.Simple.SimpleNavigatorTests
{
    public sealed class WhenConstructorIsCalled
    {
        [Test]
        public void GivenNullProviderThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new SimpleNavigator(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("provider");
            exception.Message.ShouldStartWith("A service provider is required for navigation.");
        }
    }
}