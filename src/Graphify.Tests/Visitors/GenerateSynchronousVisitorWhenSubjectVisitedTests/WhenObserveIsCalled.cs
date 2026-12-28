namespace Graphify.Visitors.GenerateSynchronousVisitorWhenSubjectVisitedTests
{
    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateSynchronousVisitorWhenSubjectVisited().Observe(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(GenerateSynchronousVisitorWhenSubjectVisited_Resources.ObserveInstanceRequired);
        }
    }
}