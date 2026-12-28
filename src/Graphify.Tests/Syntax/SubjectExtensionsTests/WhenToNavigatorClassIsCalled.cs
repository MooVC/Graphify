namespace Graphify.Syntax.SubjectExtensionsTests
{
    using static Graphify.Syntax.SubjectExtensions_Resources;

    public sealed class WhenToNavigatorClassIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToNavigatorClass(default!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ToNavigatorClassSubjectRequired);
        }
    }
}