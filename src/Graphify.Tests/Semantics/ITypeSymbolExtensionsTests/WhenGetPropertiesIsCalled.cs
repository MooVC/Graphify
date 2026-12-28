namespace Graphify.Semantics.ITypeSymbolExtensionsTests
{
    using Microsoft.CodeAnalysis;
    using static Graphify.Semantics.ITypeSymbolExtensions_Resources;

    public sealed class WhenGetPropertiesIsCalled
    {
        [Test]
        public void GivenNullTypeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.GetProperties(default!, 1, 0);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("type");
            exception.Message.ShouldStartWith(GetPropertiesTypeRequired);
        }

        [Test]
        public void GivenNullTypeWhenLevelIsOmittedThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.GetProperties(default!, 1);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("type");
            exception.Message.ShouldStartWith(GetPropertiesTypeRequired);
        }

        [Test]
        public void GivenExcessiveLevelThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.GetProperties(Substitute.For<ITypeSymbol>(), 1, 2);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("level");
            exception.Message.ShouldStartWith(GetPropertiesLevelExceedsDepth);
        }
    }
}