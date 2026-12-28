namespace Graphify.Model.SubjectTests
{
    using static Graphify.Model.Subject_Resources;

    public sealed class WhenQualifyIsCalled
    {
        [Test]
        [Arguments(default(string?))]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNameThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = new Subject().Qualify(value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("name");
            exception.Message.ShouldStartWith(QualifyNameRequired);
        }
    }
}