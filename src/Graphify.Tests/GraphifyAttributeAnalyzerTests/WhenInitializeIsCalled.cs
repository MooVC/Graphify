namespace Graphify.GraphifyAttributeAnalyzerTests
{
    using static Graphify.AttributeAnalyzer_Resources;

    public sealed class WhenInitializeIsCalled
    {
        [Test]
        public void GivenNullContextThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => new GraphifyAttributeAnalyzer().Initialize(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(InitializeContextRequired);
        }
    }
}