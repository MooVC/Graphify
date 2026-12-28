namespace Graphify.Syntax.SubjectExtensionsTests
{
    public sealed class WhenToNavigatorClassIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorClass(null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(SubjectExtensions_ToNavigatorClass_Resources.ToNavigatorClassSubjectRequired);
        }
    }
}