namespace Graphify.Console.NavigatorExtensionsTests
{
    public sealed class WhenEmptyIsCalled
    {
        [Test]
        public async Task GivenNullProviderThenArgumentNullExceptionIsThrown()
        {
            // Arrange
            await using IAsyncEnumerator<string> enumerator = NavigatorExtensions
                .Empty<string>(default!)
                .GetAsyncEnumerator();

            // Act
            Func<Task> act = () => enumerator
                .MoveNextAsync()
                .AsTask();

            // Assert
            ArgumentNullException exception = await act.ShouldThrowAsync<ArgumentNullException>();
            exception.ParamName.ShouldBe("provider");
            exception.Message.ShouldStartWith("A service provider is required for navigation.");
        }
    }
}