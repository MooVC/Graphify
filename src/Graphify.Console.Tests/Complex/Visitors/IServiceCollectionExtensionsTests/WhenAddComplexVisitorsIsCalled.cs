namespace Graphify.Console.Complex.Visitors.IServiceCollectionExtensionsTests
{
    using static Graphify.Console.Complex.Visitors.IServiceCollectionExtensions_Resources;

    public sealed class WhenAddComplexVisitorsIsCalled
    {
        [Test]
        public void GivenNullServicesThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IServiceCollectionExtensions.AddComplexVisitors(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("services");
            exception.Message.ShouldStartWith(AddComplexVisitorsServicesRequired);
        }
    }
}