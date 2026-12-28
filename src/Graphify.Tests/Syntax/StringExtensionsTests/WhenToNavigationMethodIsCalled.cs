namespace Graphify.Syntax.StringExtensionsTests
{
    using static Graphify.Syntax.StringExtensions_Resources;

    public sealed class WhenToNavigationMethodIsCalled
    {
        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNameThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = StringExtensions.ToNavigationMethod(value, false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("name");
            exception.Message.ShouldStartWith(ToNavigationMethodNameRequired);
        }
    }
}