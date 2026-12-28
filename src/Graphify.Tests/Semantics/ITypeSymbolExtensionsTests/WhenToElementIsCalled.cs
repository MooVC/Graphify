namespace Graphify.Semantics.ITypeSymbolExtensionsTests
{
    using Microsoft.CodeAnalysis;

    public sealed class WhenToElementIsCalled
    {
        [Test]
        public void GivenNullTypeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.ToElement(null!, Substitute.For<ITypeSymbol>(), 1, 0);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("type");
            exception.Message.ShouldStartWith(ITypeSymbolExtensions_ToElement_Resources.ToElementTypeRequired);
        }

        [Test]
        public void GivenNullContainerThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.ToElement(Substitute.For<ITypeSymbol>(), null!, 1, 0);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("container");
            exception.Message.ShouldStartWith(ITypeSymbolExtensions_ToElement_Resources.ToElementContainerRequired);
        }

        [Test]
        public void GivenExcessiveLevelThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.ToElement(Substitute.For<ITypeSymbol>(), Substitute.For<ITypeSymbol>(), 1, 2);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("level");
            exception.Message.ShouldStartWith(ITypeSymbolExtensions_ToElement_Resources.ToElementLevelExceedsDepth);
        }
    }
}