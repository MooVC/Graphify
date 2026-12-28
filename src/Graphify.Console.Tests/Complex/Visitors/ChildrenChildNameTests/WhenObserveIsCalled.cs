namespace Graphify.Console.Complex.Visitors.ChildrenChildNameTests
{
    using static Graphify.Console.Complex.Visitors.ChildrenChildName_Resources;

    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new ChildrenChildName().Observe(default!, CancellationToken.None);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(ObserveInstanceRequired);
        }
    }
}