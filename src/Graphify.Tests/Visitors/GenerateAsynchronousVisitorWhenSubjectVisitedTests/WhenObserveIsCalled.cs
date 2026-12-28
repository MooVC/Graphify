namespace Graphify.Visitors.GenerateAsynchronousVisitorWhenSubjectVisitedTests
{
    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateAsynchronousVisitorWhenSubjectVisited().Observe(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(GenerateAsynchronousVisitorWhenSubjectVisited_Resources.ObserveInstanceRequired);
        }
    }
}