namespace Graphify.Semantics.ISymbolExtensionsTests
{
    using static Graphify.Semantics.ISymbolExtensions_Resources;

    public sealed class WhenIsGraphifyIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = ISymbolExtensions.IsGraphify(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(IsGraphifySubjectRequired);
        }
    }
}