namespace Graphify.Syntax.SymbolExtensionsTests
{
    using static Graphify.Syntax.SymbolExtensions_Resources;

    public sealed class WhenToSequenceIsCalled
    {
        [Test]
        public void GivenNullElementThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SymbolExtensions.ToSequence(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("element");
            exception.Message.ShouldStartWith(ToSequenceElementRequired);
        }
    }
}