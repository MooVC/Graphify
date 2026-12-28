namespace Graphify.Syntax.SubjectExtensionsTests
{
    using Graphify.Model;

    public sealed class WhenToNavigatorSourceIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorSource(null!, "navigate", "invoke", "property", false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(SubjectExtensions_ToNavigatorSource_Resources.ToNavigatorSourceSubjectRequired);
        }

        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNavigateBodyThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorSource(new Subject(), value, "invoke", "property", false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("navigateBody");
            exception.Message.ShouldStartWith(SubjectExtensions_ToNavigatorSource_Resources.ToNavigatorSourceNavigateBodyRequired);
        }

        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankInvokeBodyThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorSource(new Subject(), "navigate", value, "property", false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("invokeBody");
            exception.Message.ShouldStartWith(SubjectExtensions_ToNavigatorSource_Resources.ToNavigatorSourceInvokeBodyRequired);
        }

        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankPropertyCallThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorSource(new Subject(), "navigate", "invoke", value, false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("propertyCall");
            exception.Message.ShouldStartWith(SubjectExtensions_ToNavigatorSource_Resources.ToNavigatorSourcePropertyCallRequired);
        }
    }
}