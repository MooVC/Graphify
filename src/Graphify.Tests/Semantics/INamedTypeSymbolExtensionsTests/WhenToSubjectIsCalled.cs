namespace Graphify.Semantics.INamedTypeSymbolExtensionsTests
{
    using Graphify.Model;
    using Microsoft.CodeAnalysis;

    public sealed class WhenToSubjectIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.ToSubject(null!, 1, Modes.Synchronous, [], false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(INamedTypeSymbolExtensions_ToSubject_Resources.ToSubjectSubjectRequired);
        }

        [Test]
        public void GivenUndefinedModeThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.ToSubject(Substitute.For<INamedTypeSymbol>(), 1, (Modes)int.MaxValue, [], false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("mode");
            exception.Message.ShouldStartWith(INamedTypeSymbolExtensions_ToSubject_Resources.ToSubjectModeInvalid);
        }

        [Test]
        public void GivenDefaultNestingThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.ToSubject(Substitute.For<INamedTypeSymbol>(), 1, Modes.Synchronous, default, false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("nesting");
            exception.Message.ShouldStartWith(INamedTypeSymbolExtensions_ToSubject_Resources.ToSubjectNestingInitialized);
        }

        [Test]
        public void GivenNullEnclosingDeclarationInCollectionThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = INamedTypeSymbolExtensions.ToSubject(Substitute.For<INamedTypeSymbol>(), 1, Modes.Synchronous, [null!], false);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("nesting");
            exception.Message.ShouldStartWith(INamedTypeSymbolExtensions_ToSubject_Resources.ToSubjectNestingWithoutNulls);
        }
    }
}