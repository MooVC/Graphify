namespace Graphify.Syntax.SymbolExtensionsTests
{
    using static Graphify.Syntax.SymbolExtensions_Resources;

    public sealed class WhenToGraphIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SymbolExtensions.ToGraph(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ToGraphSubjectRequired);
        }
    }
}