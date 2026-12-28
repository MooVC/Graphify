namespace Graphify.Semantics.ISymbolExtensionsTests
{
    using static Graphify.Semantics.ISymbolExtensions_Resources;

    public sealed class WhenIsTraverseIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ISymbolExtensions.IsTraverse(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(IsTraverseSubjectRequired);
        }
    }
}