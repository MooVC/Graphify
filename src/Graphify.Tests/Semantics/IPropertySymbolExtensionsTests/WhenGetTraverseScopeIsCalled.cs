namespace Graphify.Semantics.IPropertySymbolExtensionsTests
{
    using Graphify.Model;
    using static Graphify.Semantics.IPropertySymbolExtensions_Resources;

    public sealed class WhenGetTraverseScopeIsCalled
    {
        [Test]
        public void GivenNullPropertyThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IPropertySymbolExtensions.GetTraverseScope(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("property");
            exception.Message.ShouldStartWith(GetTraverseScopePropertyRequired);
        }
    }
}