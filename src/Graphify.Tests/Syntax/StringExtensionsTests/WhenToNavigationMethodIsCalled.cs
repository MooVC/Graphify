namespace Graphify.Syntax.StringExtensionsTests
{
    public sealed class WhenToNavigationMethodIsCalled
    {
        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNameThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = StringExtensions.ToNavigationMethod(value, false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("name");
            exception.Message.ShouldStartWith(StringExtensions_ToNavigationMethod_Resources.ToNavigationMethodNameRequired);
        }
    }
}