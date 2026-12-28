namespace Graphify.Console.NavigatorExtensionsTests
{
    public sealed class WhenConcatIsCalled
    {
        [Test]
        public async Task GivenNullProviderThenArgumentNullExceptionIsThrown()
        {
            // Arrange
            await using IAsyncEnumerator<string> enumerator = NavigatorExtensions
                .Concat<string>(default!, default!, default!, CancellationToken.None)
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