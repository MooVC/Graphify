namespace Graphify.Visitors.GenerateAsynchronousRegistrationWhenSubjectVisitedTests
{
    using static Graphify.Visitors.GenerateAsynchronousRegistrationWhenSubjectVisited_Resources;

    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerateAsynchronousRegistrationWhenSubjectVisited().Observe(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(ObserveInstanceRequired);
        }
    }
}