namespace Graphify.Syntax.SubjectExtensionsTests
{
    using Graphify.Model;
    using static Graphify.Syntax.SubjectExtensions_Resources;

    public sealed class WhenToNavigatorSourceIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorSource(default!, "navigate", "invoke", "property", false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ToNavigatorSourceSubjectRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNavigateBodyThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorSource(new Subject(), value, "invoke", "property", false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("navigateBody");
            exception.Message.ShouldStartWith(ToNavigatorSourceNavigateBodyRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankInvokeBodyThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorSource(new Subject(), "navigate", value, "property", false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("invokeBody");
            exception.Message.ShouldStartWith(ToNavigatorSourceInvokeBodyRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankPropertyCallThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorSource(new Subject(), "navigate", "invoke", value, false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("propertyCall");
            exception.Message.ShouldStartWith(ToNavigatorSourcePropertyCallRequired);
        }
    }
}