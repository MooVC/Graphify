namespace Graphify.TraverseAttributeGeneratorTests
{
    using static Graphify.TraverseAttributeGenerator_Resources;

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
            exception.Message.ShouldStartWith(InitializeContextRequired);
        }
    }
}