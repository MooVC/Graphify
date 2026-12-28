namespace Graphify.Semantics.ISymbolExtensionsTests
{
    public sealed class WhenIsGraphifyIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ISymbolExtensions.IsGraphify(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ISymbolExtensions_IsGraphify_Resources.IsGraphifySubjectRequired);
        }
    }
}