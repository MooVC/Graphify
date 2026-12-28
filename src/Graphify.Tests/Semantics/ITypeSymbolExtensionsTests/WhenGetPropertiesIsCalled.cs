namespace Graphify.Semantics.ITypeSymbolExtensionsTests
{
    using Microsoft.CodeAnalysis;

    public sealed class WhenGetPropertiesIsCalled
    {
        [Test]
        public void GivenNullTypeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.GetProperties(null!, 1, 0);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("type");
            exception.Message.ShouldStartWith(ITypeSymbolExtensions_GetProperties_Resources.GetPropertiesTypeRequired);
        }

        [Test]
        public void GivenNullTypeWhenLevelIsOmittedThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.GetProperties(null!, 1);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("type");
            exception.Message.ShouldStartWith(ITypeSymbolExtensions_GetProperties_Resources.GetPropertiesTypeRequired);
        }

        [Test]
        public void GivenExcessiveLevelThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.GetProperties(Substitute.For<ITypeSymbol>(), 1, 2);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("level");
            exception.Message.ShouldStartWith(ITypeSymbolExtensions_GetProperties_Resources.GetPropertiesLevelExceedsDepth);
        }
    }
}