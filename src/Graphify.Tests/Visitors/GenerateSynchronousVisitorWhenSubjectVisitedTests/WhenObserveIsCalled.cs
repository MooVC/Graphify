namespace Graphify.Visitors.GenerateSynchronousVisitorWhenSubjectVisitedTests
{
    using static Graphify.Visitors.GenerateSynchronousVisitorWhenSubjectVisited_Resources;

    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateSynchronousVisitorWhenSubjectVisited().Observe(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(ObserveInstanceRequired);
        }
    }
}