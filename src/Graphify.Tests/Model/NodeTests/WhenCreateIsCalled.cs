namespace Graphify.Model.NodeTests
{
    using static Graphify.Model.Node_Resources;

    public sealed class WhenCreateIsCalled
    {
        [Test]
        public void GivenDefaultPropertiesThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = Node.Create(default, 1);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("properties");
            exception.Message.ShouldStartWith(CreatePropertiesInitialized);
        }

        [Test]
        public void GivenNullPropertyInCollectionThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = Node.Create([default!], 1);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("properties");
            exception.Message.ShouldStartWith(CreatePropertiesWithoutNulls);
        }
    }
}