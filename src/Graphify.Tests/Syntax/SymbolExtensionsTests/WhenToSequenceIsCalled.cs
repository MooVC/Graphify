namespace Graphify.Syntax.SymbolExtensionsTests
{
    public sealed class WhenToSequenceIsCalled
    {
        [Test]
        public void GivenNullElementThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SymbolExtensions.ToSequence(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("element");
            exception.Message.ShouldStartWith(SymbolExtensions_ToSequence_Resources.ToSequenceElementRequired);
        }
    }
}