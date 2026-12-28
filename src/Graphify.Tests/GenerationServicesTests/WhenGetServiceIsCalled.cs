namespace Graphify.GenerationServicesTests
{
    public sealed class WhenGetServiceIsCalled
    {
        [Test]
        public void GivenNullServiceTypeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = new GenerationServices().GetService(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("serviceType");
            exception.Message.ShouldStartWith(GenerationServices_Resources.GetServiceServiceTypeRequired);
        }
    }
}