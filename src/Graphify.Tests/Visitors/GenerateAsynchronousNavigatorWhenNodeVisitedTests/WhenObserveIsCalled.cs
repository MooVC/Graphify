namespace Graphify.Visitors.GenerateAsynchronousNavigatorWhenNodeVisitedTests
{
    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateAsynchronousNavigatorWhenNodeVisited().Observe(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(GenerateAsynchronousNavigatorWhenNodeVisited_Resources.ObserveInstanceRequired);
        }
    }
}