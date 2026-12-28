namespace Graphify.Semantics.ITypeSymbolExtensionsTests
{
    using Microsoft.CodeAnalysis;

    public sealed class WhenIsSequenceIsCalled
    {
        [Test]
        public void GivenNullTypeThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.IsSequence(null!, Substitute.For<ITypeSymbol>(), 1, 0, out _);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("type");
            exception.Message.ShouldStartWith(ITypeSymbolExtensions_IsSequence_Resources.IsSequenceTypeRequired);
        }

        [Test]
        public void GivenNullContainerThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.IsSequence(Substitute.For<ITypeSymbol>(), null!, 1, 0, out _);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("container");
            exception.Message.ShouldStartWith(ITypeSymbolExtensions_IsSequence_Resources.IsSequenceContainerRequired);
        }

        [Test]
        public void GivenExcessiveLevelThenArgumentOutOfRangeExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ITypeSymbolExtensions.IsSequence(Substitute.For<ITypeSymbol>(), Substitute.For<ITypeSymbol>(), 1, 2, out _);

            // Assert
            ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
            exception.ParamName.ShouldBe("level");
            exception.Message.ShouldStartWith(ITypeSymbolExtensions_IsSequence_Resources.IsSequenceLevelExceedsDepth);
        }
    }
}