namespace Graphify.Console.Complex.Visitors.IServiceCollectionExtensionsTests
{
    public sealed class WhenAddComplexVisitorsIsCalled
    {
        [Test]
        public void GivenNullServicesThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IServiceCollectionExtensions.AddComplexVisitors(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("services");
            exception.Message.ShouldStartWith(IServiceCollectionExtensions_AddComplexVisitors_Resources.AddComplexVisitorsServicesRequired);
        }
    }
}