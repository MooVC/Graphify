namespace Graphify.Syntax.SymbolExtensionsTests
{
    public sealed class WhenToGraphIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SymbolExtensions.ToGraph(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(SymbolExtensions_ToGraph_Resources.ToGraphSubjectRequired);
        }
    }
}