namespace Graphify.Console.Complex.Visitors.ChildrenChildNameTests
{
    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new ChildrenChildName().Observe(null!, CancellationToken.None);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(ChildrenChildName_Resources.ObserveInstanceRequired);
        }
    }
}