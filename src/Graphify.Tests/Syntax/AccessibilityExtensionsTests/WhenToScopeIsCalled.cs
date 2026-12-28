namespace Graphify.Syntax.AccessibilityExtensionsTests
{
    using Microsoft.CodeAnalysis;
    using static Graphify.Syntax.AccessibilityExtensions_Resources;

    public sealed class WhenToScopeIsCalled
    {
        [Test]
        public void GivenUndefinedAccessibilityThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = AccessibilityExtensions.ToScope((Accessibility)int.MaxValue);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("accessibility");
            exception.Message.ShouldStartWith(ToScopeAccessibilityInvalid);
        }
    }
}