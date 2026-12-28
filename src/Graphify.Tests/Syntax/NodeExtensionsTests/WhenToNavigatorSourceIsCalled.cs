namespace Graphify.Syntax.NodeExtensionsTests
{
    using Graphify.Model;
    using static Graphify.Syntax.NodeExtensions_Resources;

    public sealed class WhenToNavigatorSourceIsCalled
    {
        [Test]
        public void GivenNullNodeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = NodeExtensions.ToNavigatorSource(default!, new Subject(), "body", "property", "element", false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("node");
            exception.Message.ShouldStartWith(ToNavigatorSourceNodeRequired);
        }

        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Arrange
            Node node = Node.Create([new Property()], 1)[0];

            // Act
            Action act = () => _ = NodeExtensions.ToNavigatorSource(node, default!, "body", "property", "element", false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ToNavigatorSourceSubjectRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankTemplateThenArgumentExceptionIsThrown(string? value)
        {
            // Arrange
            Node node = Node.Create([new Property()], 1)[0];

            // Act
            Action act = () => _ = NodeExtensions.ToNavigatorSource(node, new Subject(), value, "property", "element", false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("template");
            exception.Message.ShouldStartWith(ToNavigatorSourceTemplateRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankPropertyCallThenArgumentExceptionIsThrown(string? value)
        {
            // Arrange
            Node node = Node.Create([new Property()], 1)[0];

            // Act
            Action act = () => _ = NodeExtensions.ToNavigatorSource(node, new Subject(), "body", value, "element", false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("propertyCall");
            exception.Message.ShouldStartWith(ToNavigatorSourcePropertyCallRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankElementCallThenArgumentExceptionIsThrown(string? value)
        {
            // Arrange
            Node node = Node.Create([new Property()], 1)[0];

            // Act
            Action act = () => _ = NodeExtensions.ToNavigatorSource(node, new Subject(), "body", "property", value, false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("elementCall");
            exception.Message.ShouldStartWith(ToNavigatorSourceElementCallRequired);
        }
    }
}