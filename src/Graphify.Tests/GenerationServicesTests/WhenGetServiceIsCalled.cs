namespace Graphify.GenerationServicesTests
{
    using static Graphify.GenerationServices_Resources;

    public sealed class WhenGetServiceIsCalled
    {
        [Test]
        public void GivenNullServiceTypeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerationServices().GetService(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("serviceType");
            exception.Message.ShouldStartWith(GetServiceServiceTypeRequired);
        }
    }
}