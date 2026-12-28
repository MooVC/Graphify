namespace Graphify.Console.Complex.Visitors.NameLengthTests
{
    public sealed class WhenObserveIsCalled
    {
        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new NameLength().Observe(null!, CancellationToken.None);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(NameLength_Resources.ObserveInstanceRequired);
        }
    }
}