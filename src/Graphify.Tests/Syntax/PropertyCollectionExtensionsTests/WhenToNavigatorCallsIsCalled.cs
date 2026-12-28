namespace Graphify.Syntax.PropertyCollectionExtensionsTests
{
    using Graphify.Model;

    public sealed class WhenToNavigatorCallsIsCalled
    {
        [Test]
        public void GivenDefaultPropertiesThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls(default, string.Empty, string.Empty, "property");

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("properties");
            exception.Message.ShouldStartWith(PropertyCollectionExtensions_ToNavigatorCalls_Resources.ToNavigatorCallsPropertiesInitialized);
        }

        [Test]
        public void GivenNullMethodThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([], null!, string.Empty, "property");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("method");
            exception.Message.ShouldStartWith(PropertyCollectionExtensions_ToNavigatorCalls_Resources.ToNavigatorCallsMethodRequired);
        }

        [Test]
        public void GivenNullArgumentsThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([], string.Empty, null!, "property");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("arguments");
            exception.Message.ShouldStartWith(PropertyCollectionExtensions_ToNavigatorCalls_Resources.ToNavigatorCallsArgumentsRequired);
        }

        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankPropertyCallThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([], string.Empty, string.Empty, value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("propertyCall");
            exception.Message.ShouldStartWith(PropertyCollectionExtensions_ToNavigatorCalls_Resources.ToNavigatorCallsPropertyCallRequired);
        }

        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankElementCallThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([], string.Empty, string.Empty, "property", new Element(), value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("elementCall");
            exception.Message.ShouldStartWith(PropertyCollectionExtensions_ToNavigatorCalls_Resources.ToNavigatorCallsElementCallRequired);
        }

        [Test]
        public void GivenNullPropertyInCollectionThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([null!], string.Empty, string.Empty, "property");

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("properties");
            exception.Message.ShouldStartWith(PropertyCollectionExtensions_ToNavigatorCalls_Resources.ToNavigatorCallsPropertiesWithoutNulls);
        }
    }
}