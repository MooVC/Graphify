namespace Graphify.Visitors.GenerateAsynchronousRegistrationWhenSubjectVisitedTests
{
    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateAsynchronousRegistrationWhenSubjectVisited().Observe(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(GenerateAsynchronousRegistrationWhenSubjectVisited_Resources.ObserveInstanceRequired);
        }
    }
}