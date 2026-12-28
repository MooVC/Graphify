namespace Graphify.NavigatorExtensionsGeneratorTests
{
    using static Graphify.NavigatorExtensionsGenerator_Resources;

    public sealed class WhenInitializeIsCalled
    {
        [Test]
        public void GivenDefaultContextThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => new NavigatorExtensionsGenerator().Initialize(default);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("context");
            exception.Message.ShouldStartWith(InitializeContextRequired);
        }
    }
}