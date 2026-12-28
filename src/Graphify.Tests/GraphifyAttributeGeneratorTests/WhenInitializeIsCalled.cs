namespace Graphify.GraphifyAttributeGeneratorTests
{
    using static Graphify.GraphifyAttributeGenerator_Resources;

    public sealed class WhenInitializeIsCalled
    {
        [Test]
        public void GivenDefaultContextThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => new GraphifyAttributeGenerator().Initialize(default);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(InitializeContextRequired);
        }
    }
}