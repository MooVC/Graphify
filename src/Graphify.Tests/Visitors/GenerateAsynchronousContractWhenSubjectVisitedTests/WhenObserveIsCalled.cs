namespace Graphify.Visitors.GenerateAsynchronousContractWhenSubjectVisitedTests
{
    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateAsynchronousContractWhenSubjectVisited().Observe(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(GenerateAsynchronousContractWhenSubjectVisited_Resources.ObserveInstanceRequired);
        }
    }
}