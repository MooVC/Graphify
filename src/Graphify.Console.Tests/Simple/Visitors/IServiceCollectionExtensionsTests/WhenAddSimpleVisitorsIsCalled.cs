namespace Graphify.Console.Simple.Visitors.IServiceCollectionExtensionsTests
{
    using static Graphify.Console.Simple.Visitors.IServiceCollectionExtensions_Resources;

    public sealed class WhenAddSimpleVisitorsIsCalled
    {
        [Test]
        public void GivenNullServicesThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IServiceCollectionExtensions.AddSimpleVisitors(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("services");
            exception.Message.ShouldStartWith(AddSimpleVisitorsServicesRequired);
        }
    }
}