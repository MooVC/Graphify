namespace Graphify.Console.Simple.Visitors.IServiceCollectionExtensionsTests
{
    public sealed class WhenAddSimpleVisitorsIsCalled
    {
        [Test]
        public void GivenNullServicesThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IServiceCollectionExtensions.AddSimpleVisitors(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("services");
            exception.Message.ShouldStartWith(IServiceCollectionExtensions_AddSimpleVisitors_Resources.AddSimpleVisitorsServicesRequired);
        }
    }
}