namespace Graphify.Syntax.PropertyCollectionExtensionsTests
{
    using Graphify.Model;
    using static Graphify.Syntax.PropertyCollectionExtensions_Resources;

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
            exception.Message.ShouldStartWith(ToNavigatorCallsPropertiesInitialized);
        }

        [Test]
        public void GivenNullMethodThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([], default!, string.Empty, "property");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("method");
            exception.Message.ShouldStartWith(ToNavigatorCallsMethodRequired);
        }

        [Test]
        public void GivenNullArgumentsThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([], string.Empty, default!, "property");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("arguments");
            exception.Message.ShouldStartWith(ToNavigatorCallsArgumentsRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankPropertyCallThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([], string.Empty, string.Empty, value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("propertyCall");
            exception.Message.ShouldStartWith(ToNavigatorCallsPropertyCallRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankElementCallThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([], string.Empty, string.Empty, "property", new Element(), value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("elementCall");
            exception.Message.ShouldStartWith(ToNavigatorCallsElementCallRequired);
        }

        [Test]
        public void GivenNullPropertyInCollectionThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = PropertyCollectionExtensions.ToNavigatorCalls([default!], string.Empty, string.Empty, "property");

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("properties");
            exception.Message.ShouldStartWith(ToNavigatorCallsPropertiesWithoutNulls);
        }
    }
}