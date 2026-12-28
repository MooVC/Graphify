namespace Graphify.Visitors.GenerateSynchronousNavigatorWhenSubjectVisitedTests
{
    using static Graphify.Visitors.GenerateSynchronousNavigatorWhenSubjectVisited_Resources;

    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateSynchronousNavigatorWhenSubjectVisited().Observe(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(ObserveInstanceRequired);
        }
    }
}