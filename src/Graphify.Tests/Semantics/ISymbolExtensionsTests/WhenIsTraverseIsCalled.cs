namespace Graphify.Semantics.ISymbolExtensionsTests
{
    public sealed class WhenIsTraverseIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ISymbolExtensions.IsTraverse(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ISymbolExtensions_IsTraverse_Resources.IsTraverseSubjectRequired);
        }
    }
}