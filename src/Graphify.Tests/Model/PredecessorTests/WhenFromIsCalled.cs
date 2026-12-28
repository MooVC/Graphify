namespace Graphify.Model.PredecessorTests
{
    public sealed class WhenFromIsCalled
    {
        [Test]
        public void GivenNullElementThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = Predecessor.From(null!, "public");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("element");
            exception.Message.ShouldStartWith(Predecessor_Resources.FromElementRequired);
        }

        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankDeclarationThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = Predecessor.From(new Element(), value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("declaration");
            exception.Message.ShouldStartWith(Predecessor_Resources.FromDeclarationRequired);
        }

        [Test]
        public void GivenNullPropertyThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = Predecessor.From(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("property");
            exception.Message.ShouldStartWith(Predecessor_Resources.FromPropertyRequired);
        }
    }
}