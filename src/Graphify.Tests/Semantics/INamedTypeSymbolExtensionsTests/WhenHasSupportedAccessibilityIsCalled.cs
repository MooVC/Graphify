namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    public sealed class WhenHasSupportedAccessibilityIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.HasSupportedAccessibility(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(INamedTypeSymbolExtensions_HasSupportedAccessibility_Resources.HasSupportedAccessibilitySubjectRequired);
        }
    }
}