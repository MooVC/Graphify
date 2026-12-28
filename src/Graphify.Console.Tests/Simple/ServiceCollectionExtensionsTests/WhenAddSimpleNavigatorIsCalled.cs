namespace Graphify.Console.Simple.ServiceCollectionExtensionsTests
{
    public sealed class WhenAddSimpleNavigatorIsCalled
    {
        [Test]
        public void GivenNullServicesThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ServiceCollectionExtensions.AddSimpleNavigator(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("services");
            exception.Message.ShouldStartWith("A service collection is required to register the navigator.");
        }
    }
}