namespace Graphify.Syntax.NodeExtensionsTests
{
    using Graphify.Model;

    public sealed class WhenToNavigatorSourceIsCalled
    {
        [Test]
        public void GivenNullNodeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = NodeExtensions.ToNavigatorSource(null!, new Subject(), "body", "property", "element", false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("node");
            exception.Message.ShouldStartWith(NodeExtensions_ToNavigatorSource_Resources.ToNavigatorSourceNodeRequired);
        }

        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Arrange
            Node node = Node.Create([new Property()], 1)[0];

            // Act
            Action act = () => _ = NodeExtensions.ToNavigatorSource(node, null!, "body", "property", "element", false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(NodeExtensions_ToNavigatorSource_Resources.ToNavigatorSourceSubjectRequired);
        }

        [Test]
        [Arguments((string?)null)]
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
            exception.Message.ShouldStartWith(NodeExtensions_ToNavigatorSource_Resources.ToNavigatorSourceTemplateRequired);
        }

        [Test]
        [Arguments((string?)null)]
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
            exception.Message.ShouldStartWith(NodeExtensions_ToNavigatorSource_Resources.ToNavigatorSourcePropertyCallRequired);
        }

        [Test]
        [Arguments((string?)null)]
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
            exception.Message.ShouldStartWith(NodeExtensions_ToNavigatorSource_Resources.ToNavigatorSourceElementCallRequired);
        }
    }
}