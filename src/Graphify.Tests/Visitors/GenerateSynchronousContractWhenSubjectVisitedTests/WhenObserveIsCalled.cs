namespace Graphify.Visitors.GenerateSynchronousContractWhenSubjectVisitedTests
{
    using static Graphify.Visitors.GenerateSynchronousContractWhenSubjectVisited_Resources;

    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateSynchronousContractWhenSubjectVisited().Observe(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(ObserveInstanceRequired);
        }
    }
}