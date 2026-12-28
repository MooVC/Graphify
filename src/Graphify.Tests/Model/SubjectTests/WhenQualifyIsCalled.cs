namespace Graphify.Model.SubjectTests
{
    public sealed class WhenQualifyIsCalled
    {
        [Test]
        [Arguments((string?)null)]
        [Arguments("")]
        [Arguments("   ")]
        public void GivenBlankNameThenArgumentExceptionIsThrown(string? value)
        {
            // Act
            Action act = () => _ = new Subject().Qualify(value);

            // Assert
            ArgumentException exception = act.ShouldThrow<ArgumentException>();
            exception.ParamName.ShouldBe("name");
            exception.Message.ShouldStartWith(Subject_Resources.QualifyNameRequired);
        }
    }
}