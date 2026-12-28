namespace Graphify.Syntax.SymbolExtensionsTests
{
    using static Graphify.Syntax.SymbolExtensions_Resources;

    public sealed class WhenToGraphConstraintIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SymbolExtensions.ToGraphConstraint(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ToGraphConstraintSubjectRequired);
        }
    }
}