namespace Graphify.Console.Complex.Visitors.ChildrenChildNameLengthTests
{
    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new ChildrenChildNameLength().Observe(null!, CancellationToken.None);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(ChildrenChildNameLength_Resources.ObserveInstanceRequired);
        }
    }
}