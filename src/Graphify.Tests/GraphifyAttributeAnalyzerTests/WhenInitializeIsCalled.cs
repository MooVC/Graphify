namespace Graphify.GraphifyAttributeAnalyzerTests
{
    public sealed class WhenInitializeIsCalled
    {
        [Test]
        public void GivenNullContextThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => new GraphifyAttributeAnalyzer().Initialize(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(AttributeAnalyzer_Resources.InitializeContextRequired);
        }
    }
}