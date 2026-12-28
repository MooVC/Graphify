namespace Graphify.Model.NodeTests
{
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
            exception.Message.ShouldStartWith(Node_Resources.CreatePropertiesInitialized);
        }

        [Test]
        public void GivenNullPropertyInCollectionThenArgumentExceptionIsThrown()
        {
            // Act
            Action act = () => _ = Node.Create([null!], 1);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("properties");
            exception.Message.ShouldStartWith(Node_Resources.CreatePropertiesWithoutNulls);
        }
    }
}