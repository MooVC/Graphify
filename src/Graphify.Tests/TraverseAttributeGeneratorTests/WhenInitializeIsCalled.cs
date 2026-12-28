namespace Graphify.TraverseAttributeGeneratorTests
{
    public sealed class WhenInitializeIsCalled
    {
        [Test]
        public void GivenDefaultContextThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => new TraverseAttributeGenerator().Initialize(default);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(TraverseAttributeGenerator_Resources.InitializeContextRequired);
        }
    }
}