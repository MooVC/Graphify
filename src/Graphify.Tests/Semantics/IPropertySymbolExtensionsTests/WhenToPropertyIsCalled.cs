namespace Graphify.Semantics.IPropertySymbolExtensionsTests
{
    using Graphify.Model;
    using Microsoft.CodeAnalysis;

    public sealed class WhenToPropertyIsCalled
    {
        [Test]
        public void GivenNullPropertyThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IPropertySymbolExtensions.ToProperty(null!, 1, 0, TraverseScope.All);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("property");
            exception.Message.ShouldStartWith(IPropertySymbolExtensions_ToProperty_Resources.ToPropertyPropertyRequired);
        }

        [Test]
        public void GivenExcessiveLevelThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IPropertySymbolExtensions.ToProperty(Substitute.For<IPropertySymbol>(), 1, 2, TraverseScope.All);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("level");
            exception.Message.ShouldStartWith(IPropertySymbolExtensions_ToProperty_Resources.ToPropertyLevelExceedsDepth);
        }

        [Test]
        public void GivenUndefinedScopeThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = IPropertySymbolExtensions.ToProperty(Substitute.For<IPropertySymbol>(), 1, 0, (TraverseScope)int.MaxValue);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("scope");
            exception.Message.ShouldStartWith(IPropertySymbolExtensions_ToProperty_Resources.ToPropertyScopeInvalid);
        }
    }
}