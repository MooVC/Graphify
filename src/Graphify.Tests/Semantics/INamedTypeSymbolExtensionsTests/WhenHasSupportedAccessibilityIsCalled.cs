namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    using static Graphify.Semantics.INamedTypeSymbolExtensions_Resources;

    public sealed class WhenHasSupportedAccessibilityIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.HasSupportedAccessibility(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(HasSupportedAccessibilitySubjectRequired);
        }
    }
}