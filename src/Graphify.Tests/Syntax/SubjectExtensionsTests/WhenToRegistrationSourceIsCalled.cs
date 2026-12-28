namespace Graphify.Syntax.SubjectExtensionsTests
{
    public sealed class WhenToRegistrationSourceIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToRegistrationSource(null!, false);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(SubjectExtensions_ToRegistrationSource_Resources.ToRegistrationSourceSubjectRequired);
        }
    }
}