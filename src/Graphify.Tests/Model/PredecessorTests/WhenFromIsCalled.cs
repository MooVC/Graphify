namespace Graphify.Model.PredecessorTests
{
    using static Graphify.Model.Predecessor_Resources;

    public sealed class WhenFromIsCalled
    {
        [Test]
        public void GivenNullElementThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = Predecessor.From(default!, "public");

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("element");
            exception.Message.ShouldStartWith(FromElementRequired);
        }

        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankDeclarationThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = Predecessor.From(new Element(), value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("declaration");
            exception.Message.ShouldStartWith(FromDeclarationRequired);
        }

        [Test]
        public void GivenNullPropertyThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = Predecessor.From(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("property");
            exception.Message.ShouldStartWith(FromPropertyRequired);
        }
    }
}