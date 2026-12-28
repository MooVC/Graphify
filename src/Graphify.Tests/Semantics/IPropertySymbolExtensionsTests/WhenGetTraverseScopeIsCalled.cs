namespace Graphify.Semantics.IPropertySymbolExtensionsTests
{
    using Graphify.Model;

    public sealed class WhenGetTraverseScopeIsCalled
    {
        [Test]
        public void GivenNullPropertyThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IPropertySymbolExtensions.GetTraverseScope(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("property");
            exception.Message.ShouldStartWith(IPropertySymbolExtensions_GetTraverseScope_Resources.GetTraverseScopePropertyRequired);
        }
    }
}