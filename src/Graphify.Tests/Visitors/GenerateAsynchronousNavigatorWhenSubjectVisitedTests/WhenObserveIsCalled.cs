namespace Graphify.Visitors.GenerateAsynchronousNavigatorWhenSubjectVisitedTests
{
    using static Graphify.Visitors.GenerateAsynchronousNavigatorWhenSubjectVisited_Resources;

    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateAsynchronousNavigatorWhenSubjectVisited().Observe(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(ObserveInstanceRequired);
        }
    }
}