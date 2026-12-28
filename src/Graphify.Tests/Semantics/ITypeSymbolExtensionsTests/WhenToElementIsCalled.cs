namespace Graphify.Semantics.ITypeSymbolExtensionsTests
{
    using Microsoft.CodeAnalysis;
    using static Graphify.Semantics.ITypeSymbolExtensions_Resources;

    public sealed class WhenToElementIsCalled
    {
        [Test]
        public void GivenNullTypeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.ToElement(default!, Substitute.For<ITypeSymbol>(), 1, 0);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("type");
            exception.Message.ShouldStartWith(ToElementTypeRequired);
        }

        [Test]
        public void GivenNullContainerThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.ToElement(Substitute.For<ITypeSymbol>(), default!, 1, 0);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("container");
            exception.Message.ShouldStartWith(ToElementContainerRequired);
        }

        [Test]
        public void GivenExcessiveLevelThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.ToElement(Substitute.For<ITypeSymbol>(), Substitute.For<ITypeSymbol>(), 1, 2);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("level");
            exception.Message.ShouldStartWith(ToElementLevelExceedsDepth);
        }
    }
}