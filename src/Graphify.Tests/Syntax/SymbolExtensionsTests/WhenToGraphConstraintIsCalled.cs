namespace Graphify.Syntax.SymbolExtensionsTests
{
    public sealed class WhenToGraphConstraintIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SymbolExtensions.ToGraphConstraint(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(SymbolExtensions_ToGraphConstraint_Resources.ToGraphConstraintSubjectRequired);
        }
    }
}