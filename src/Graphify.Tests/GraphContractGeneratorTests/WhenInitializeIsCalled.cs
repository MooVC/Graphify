namespace Graphify.GraphContractGeneratorTests
{
    using static Graphify.GraphContractGenerator_Resources;

    public sealed class WhenInitializeIsCalled
    {
        [Test]
        public void GivenDefaultContextThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => new GraphContractGenerator().Initialize(default);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(InitializeContextRequired);
        }
    }
}