namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    using Graphify.Model;
    using Microsoft.CodeAnalysis;
    using static Graphify.Semantics.INamedTypeSymbolExtensions_Resources;

    public sealed class WhenToSubjectIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.ToSubject(default!, 1, Modes.Synchronous, [], false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ToSubjectSubjectRequired);
        }

        [Test]
        public void GivenUndefinedModeThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.ToSubject(Substitute.For<INamedTypeSymbol>(), 1, (Modes)int.MaxValue, [], false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("mode");
            exception.Message.ShouldStartWith(ToSubjectModeInvalid);
        }

        [Test]
        public void GivenDefaultNestingThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.ToSubject(Substitute.For<INamedTypeSymbol>(), 1, Modes.Synchronous, default, false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("nesting");
            exception.Message.ShouldStartWith(ToSubjectNestingInitialized);
        }

        [Test]
        public void GivenNullEnclosingDeclarationInCollectionThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.ToSubject(Substitute.For<INamedTypeSymbol>(), 1, Modes.Synchronous, [default!], false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("nesting");
            exception.Message.ShouldStartWith(ToSubjectNestingWithoutNulls);
        }
    }
}