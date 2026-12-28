namespace Graphify.Syntax
{
    using System;
    using Graphify.Model;
    using Light.GuardClauses;
    using MooVC.Syntax;
    using MooVC.Syntax.CSharp;
    using static Graphify.Names;
    using static Graphify.Syntax.SubjectExtensions_Resources;

    /// <summary>
    /// Provides extensions for generating a subject's navigator, visitor type and service registration.
    /// </summary>
    internal static partial class SubjectExtensions
    {
        public static Source ToNavigatorSource(this Subject subject, string navigateBody, string invokeBody, string propertyCall, bool asynchronous)
        {
            _ = subject.MustNotBeNull(message: ToNavigatorSourceSubjectRequired);
            _ = navigateBody.MustNotBeNullOrWhiteSpace(message: ToNavigatorSourceNavigateBodyRequired);
            _ = invokeBody.MustNotBeNullOrWhiteSpace(message: ToNavigatorSourceInvokeBodyRequired);
            _ = propertyCall.MustNotBeNullOrWhiteSpace(message: ToNavigatorSourcePropertyCallRequired);

            string name = GetNavigatorName(subject.Name);
            string visitor = subject.Qualify($"{InterfaceNamePrefix}{subject.Name}{VisitorTypeSuffix}");
            var root = subject.Type.ToSymbol();
            var contract = subject
                .Qualify(GetNavigatorContractName(subject.Name))
                .ToSymbol();

            string calls = subject.Depth > 0
                ? subject.Properties
                    .ToNavigatorCalls(string.Empty, string.Empty, propertyCall)
                    .Trim()
                : string.Empty;

            if (calls.Length > 0)
            {
                calls = string.Concat("\n\n", calls);
            }

            Method navigate = "Navigate"
                .ToNavigationMethod(asynchronous)
                .Accepts(parameter => parameter
                    .Named(RootPropertyName)
                    .OfType(root))
                .WithBody(Snippet.From(Configuration.Options, string.Format(navigateBody, calls, subject.GraphQualification, visitor)));

            Method invoke = CreateInvoke(subject, root, invokeBody, visitor, asynchronous);

            if (asynchronous)
            {
                navigate = navigate.Accepts(NavigatorDeclarations.Cancellation);
                invoke = invoke.Accepts(NavigatorDeclarations.Cancellation);
            }

            var code = subject
                .ToNavigatorClass()
                .Implements(contract)
                .WithFields(provider => provider
                    .Named("_provider")
                    .OfType(typeof(IServiceProvider)))
                .WithConstructors(constructor => constructor
                    .WithParameters(parameter => parameter
                        .Named("Provider")
                        .OfType("global::System.IServiceProvider".ToSymbol()))
                    .WithBody(Snippet.From(Configuration.Options, GenerateConstructorBody)))
                .WithMethods(navigate, invoke)
                .ToSnippet(Configuration.Options);

            return new Source(asynchronous ? code.GuardAsync() : code, name);
        }

        private static Method CreateInvoke(Subject subject, Symbol root, string body, string visitor, bool asynchronous)
        {
            const string InstanceName = "TInstance";
            const string ResultName = "TResult";
            Symbol instance = (Qualification)InstanceName;
            Symbol result = (Qualification)ResultName;
            Symbol observer = subject.ToObserverType(instance, result);
            Constraint constraint = root.ToGraphConstraint();

            Declaration declaration = ((Declaration)"Invoke").WithArguments(
                Generic.Undefined
                    .Named(InstanceName)
                    .WithConstraints(constraint),
                Generic.Undefined.Named(ResultName));

            return Method.Undefined
                .Named(declaration)
                .WithScope(Scopes.Private)
                .Accepts(parameter => parameter
                    .Named("Instance")
                    .OfType(instance))
                .Accepts(parameter => parameter
                    .Named("Visitors")
                    .OfType(observer.ToSequence()))
                .Returns(Result.Void.OfType(result.ToSequence(asynchronous)))
                .WithBody(Snippet.From(Configuration.Options, string.Format(body, visitor)));
        }
    }
}