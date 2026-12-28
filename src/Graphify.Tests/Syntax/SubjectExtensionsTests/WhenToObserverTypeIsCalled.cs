namespace Graphify.Syntax.SubjectExtensionsTests
{
    using Graphify.Model;
    using static Graphify.Syntax.SubjectExtensions_Resources;

    public sealed class WhenToObserverTypeIsCalled
    {
        [Test]
        public void GivenNullSubjectThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToObserverType(null!, typeof(string), typeof(int));

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("subject");
            exception.Message.ShouldStartWith(ToObserverTypeSubjectRequired);
        }

        [Test]
        public void GivenNullInstanceThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToObserverType(new Subject(), null!, typeof(int));

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("instance");
            exception.Message.ShouldStartWith(ToObserverTypeInstanceRequired);
        }

        [Test]
        public void GivenNullResultThenArgumentNullExceptionIsThrown()
        {
            // Act
            Action act = () => _ = SubjectExtensions.ToObserverType(new Subject(), typeof(string), null!);

            // Assert
            ArgumentNullException exception = act.ShouldThrow<ArgumentNullException>();
            exception.ParamName.ShouldBe("result");
            exception.Message.ShouldStartWith(ToObserverTypeResultRequired);
        }
    }
}