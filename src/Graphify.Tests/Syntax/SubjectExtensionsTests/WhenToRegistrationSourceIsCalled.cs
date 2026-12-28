namespace Graphify.Syntax.SubjectExtensionsTests
{
    using static Graphify.Syntax.SubjectExtensions_Resources;

    public sealed class WhenToRegistrationSourceIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToRegistrationSource(default!, false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ToRegistrationSourceSubjectRequired);
        }
    }
}