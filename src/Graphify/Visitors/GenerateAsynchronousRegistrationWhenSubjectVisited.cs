namespace Graphify.Visitors
{
    using System.Collections.Generic;
    using Graphify.Model;
    using Graphify.Syntax;
    using Light.GuardClauses;
    using static Graphify.Visitors.GenerateAsynchronousRegistrationWhenSubjectVisited_Resources;

    /// <summary>
    /// Generates the asynchronous registration for the subject.
    /// </summary>
    internal sealed class GenerateAsynchronousRegistrationWhenSubjectVisited
        : ISubjectVisitor<Subject.Graph, Source>
    {
        /// <inheritdoc/>
        public IEnumerable<Source> Observe(Subject.Graph instance)
        {
            _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

            return Generate(instance);
        }

        private static IEnumerable<Source> Generate(Subject.Graph instance)
        {
            Subject subject = ((IGraph<Subject>)instance).Root;

            if (subject.Mode != Model.Modes.Asynchronous || subject.HasRegistration || !subject.CanRegister)
            {
                yield break;
            }

            yield return subject.ToRegistrationSource(asynchronous: true);
        }
    }
}