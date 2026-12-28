namespace Graphify.Snippets.Declarations.Synchronous;

internal static partial class Complex
{
    public static class Expected
    {
        public static readonly Generated Age = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    partial class Complex
                    {
                        public partial class Graph
                        {
                            public sealed partial class Age
                                : global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                            {
                                internal Age(global::Graphify.Testing.Synchronous.Complex root, int value)
                                {
                                    Root = root;
                                    Value = value;
                                }

                                public global::Graphify.Testing.Synchronous.Complex Root { get; private set; }

                                public int Value { get; private set; }
                            }
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.Complex.Age.g.cs");

        public static readonly Generated Children = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    partial class Complex
                    {
                        public partial class Graph
                        {
                            public sealed partial class Children
                                : global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                            {
                                internal Children(global::Graphify.Testing.Synchronous.Complex root, global::Graphify.Testing.Synchronous.Child[] value)
                                {
                                    Root = root;
                                    Value = value;
                                }

                                public global::Graphify.Testing.Synchronous.Complex Root { get; private set; }

                                public global::Graphify.Testing.Synchronous.Child[] Value { get; private set; }
                            }
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.Complex.Children.g.cs");

        public static readonly Generated ChildrenChild = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    partial class Complex
                    {
                        public partial class Graph
                        {
                            public partial class Children
                            {
                                public sealed partial class Child
                                    : global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                                {
                                    internal Child(global::Graphify.Testing.Synchronous.Complex.Graph.Children children, int index, global::Graphify.Testing.Synchronous.Complex root, global::Graphify.Testing.Synchronous.Child value)
                                    {
                                        Children = children;
                                        Index = index;
                                        Root = root;
                                        Value = value;
                                    }

                                    public global::Graphify.Testing.Synchronous.Complex.Graph.Children Children { get; private set; }

                                    public int Index { get; private set; }

                                    public global::Graphify.Testing.Synchronous.Complex Root { get; private set; }

                                    public global::Graphify.Testing.Synchronous.Child Value { get; private set; }
                                }
                            }
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.Complex.Children.Child.g.cs");

        public static readonly Generated ChildrenChildAge = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    partial class Complex
                    {
                        public partial class Graph
                        {
                            public partial class Children
                            {
                                public partial class Child
                                {
                                    public sealed partial class Age
                                        : global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                                    {
                                        internal Age(global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child child, global::Graphify.Testing.Synchronous.Complex root, int value)
                                        {
                                            Child = child;
                                            Root = root;
                                            Value = value;
                                        }

                                        public global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child Child { get; private set; }

                                        public global::Graphify.Testing.Synchronous.Complex Root { get; private set; }

                                        public int Value { get; private set; }
                                    }
                                }
                            }
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.Complex.Children.Child.Age.g.cs");

        public static readonly Generated ChildrenChildName = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    partial class Complex
                    {
                        public partial class Graph
                        {
                            public partial class Children
                            {
                                public partial class Child
                                {
                                    public sealed partial class Name
                                        : global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                                    {
                                        internal Name(global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child child, global::Graphify.Testing.Synchronous.Complex root, string value)
                                        {
                                            Child = child;
                                            Root = root;
                                            Value = value;
                                        }

                                        public global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child Child { get; private set; }

                                        public global::Graphify.Testing.Synchronous.Complex Root { get; private set; }

                                        public string Value { get; private set; }
                                    }
                                }
                            }
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.Complex.Children.Child.Name.g.cs");

        public static readonly Generated ChildrenChildNameLength = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    partial class Complex
                    {
                        public partial class Graph
                        {
                            public partial class Children
                            {
                                public partial class Child
                                {
                                    public partial class Name
                                    {
                                        public sealed partial class Length
                                            : global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                                        {
                                            internal Length(global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Name name, global::Graphify.Testing.Synchronous.Complex root, int value)
                                            {
                                                Name = name;
                                                Root = root;
                                                Value = value;
                                            }

                                            public global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Name Name { get; private set; }

                                            public global::Graphify.Testing.Synchronous.Complex Root { get; private set; }

                                            public int Value { get; private set; }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.Complex.Children.Child.Name.Length.g.cs");

        public static readonly Generated Contract = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public partial interface IComplexNavigator
                    {
                        global::System.Collections.Generic.IEnumerable<TResult> Navigate<TResult>(global::Graphify.Testing.Synchronous.Complex root);
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.IComplexNavigator.g.cs");

        public static readonly Generated Visitor = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public interface IComplexVisitor<in T, out TResult>

                        where T : class, global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                    {
                        global::System.Collections.Generic.IEnumerable<TResult> Observe(T instance);
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.IComplexVisitor.g.cs");

        public static readonly Generated Name = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    partial class Complex
                    {
                        public partial class Graph
                        {
                            public sealed partial class Name
                                : global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                            {
                                internal Name(global::Graphify.Testing.Synchronous.Complex root, string value)
                                {
                                    Root = root;
                                    Value = value;
                                }

                                public global::Graphify.Testing.Synchronous.Complex Root { get; private set; }

                                public string Value { get; private set; }
                            }
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.Complex.Name.g.cs");

        public static readonly Generated NameLength = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    partial class Complex
                    {
                        public partial class Graph
                        {
                            public partial class Name
                            {
                                public sealed partial class Length
                                    : global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                                {
                                    internal Length(global::Graphify.Testing.Synchronous.Complex.Graph.Name name, global::Graphify.Testing.Synchronous.Complex root, int value)
                                    {
                                        Name = name;
                                        Root = root;
                                        Value = value;
                                    }

                                    public global::Graphify.Testing.Synchronous.Complex.Graph.Name Name { get; private set; }

                                    public global::Graphify.Testing.Synchronous.Complex Root { get; private set; }

                                    public int Value { get; private set; }
                                }
                            }
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.Complex.Name.Length.g.cs");

        public static readonly Generated Navigator = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public sealed partial class ComplexNavigator
                        : global::Graphify.Testing.Synchronous.IComplexNavigator
                    {
                        private readonly global::System.IServiceProvider _provider;

                        public ComplexNavigator(global::System.IServiceProvider provider)
                        {
                            if (global::System.Object.ReferenceEquals(provider, null))
                            {
                                throw new global::System.ArgumentNullException(nameof(provider), "A service provider is required for navigation.");
                            }

                            _provider = provider;
                        }

                        public global::System.Collections.Generic.IEnumerable<TResult> Navigate<TResult>(global::Graphify.Testing.Synchronous.Complex root)
                        {
                            if (global::System.Object.ReferenceEquals(root, null))
                            {
                                throw new global::System.ArgumentNullException(nameof(root), "A root object is required for navigation.");
                            }

                            var results = global::System.Linq.Enumerable.Empty<TResult>();

                            if (_provider.HasVisitors(out global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<global::Graphify.Testing.Synchronous.Complex.Graph, TResult>> visitors))
                            {
                                results = Invoke<global::Graphify.Testing.Synchronous.Complex.Graph, TResult>(new global::Graphify.Testing.Synchronous.Complex.Graph(root), visitors);
                            }

                            results = global::System.Linq.Enumerable.Concat(results, NavigateAge<TResult>(root, root.Age));
                            results = global::System.Linq.Enumerable.Concat(results, NavigateChildren<TResult>(root, root.Children));
                            results = global::System.Linq.Enumerable.Concat(results, NavigateName<TResult>(root, root.Name));
                            return results;
                        }

                        private global::System.Collections.Generic.IEnumerable<TResult> Invoke<TInstance, TResult>(TInstance instance, global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<TInstance, TResult>> visitors)
                            where TInstance : class, global::Graphify.IGraph<global::Graphify.Testing.Synchronous.Complex>
                        {
                            global::System.Collections.Generic.IEnumerable<TResult> results = global::System.Linq.Enumerable.Empty<TResult>();

                            foreach (global::Graphify.Testing.Synchronous.IComplexVisitor<TInstance, TResult> visitor in visitors)
                            {
                                results = global::System.Linq.Enumerable.Concat(results, visitor.Observe(instance));
                            }

                            return results;
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ComplexNavigator.g.cs");

        public static readonly Generated NavigatorAge = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public sealed partial class ComplexNavigator
                    {
                        private global::System.Collections.Generic.IEnumerable<TResult> NavigateAge<TResult>(global::Graphify.Testing.Synchronous.Complex root, int value)
                        {
                            global::System.Collections.Generic.IEnumerable<TResult> results = global::System.Linq.Enumerable.Empty<TResult>();
                            var age = new global::Graphify.Testing.Synchronous.Complex.Graph.Age(root, value);

                            if (_provider.HasVisitors(out global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<global::Graphify.Testing.Synchronous.Complex.Graph.Age, TResult>> visitors))
                            {
                                results = global::System.Linq.Enumerable.Concat(results, Invoke<global::Graphify.Testing.Synchronous.Complex.Graph.Age, TResult>(age, visitors));
                            }

                            return results;
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ComplexNavigator.Age.g.cs");

        public static readonly Generated NavigatorChildren = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public sealed partial class ComplexNavigator
                    {
                        private global::System.Collections.Generic.IEnumerable<TResult> NavigateChildren<TResult>(global::Graphify.Testing.Synchronous.Complex root, global::Graphify.Testing.Synchronous.Child[] value)
                        {
                            global::System.Collections.Generic.IEnumerable<TResult> results = global::System.Linq.Enumerable.Empty<TResult>();
                            var children = new global::Graphify.Testing.Synchronous.Complex.Graph.Children(root, value);

                            if (_provider.HasVisitors(out global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<global::Graphify.Testing.Synchronous.Complex.Graph.Children, TResult>> visitors))
                            {
                                results = global::System.Linq.Enumerable.Concat(results, Invoke<global::Graphify.Testing.Synchronous.Complex.Graph.Children, TResult>(children, visitors));
                            }

                            results = global::System.Linq.Enumerable.Concat(results, NavigateChildrenChild<TResult>(children, root, value));

                            return results;
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ComplexNavigator.Children.g.cs");

        public static readonly Generated NavigatorChildrenChild = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public sealed partial class ComplexNavigator
                    {
                        private global::System.Collections.Generic.IEnumerable<TResult> NavigateChildrenChild<TResult>(global::Graphify.Testing.Synchronous.Complex.Graph.Children children, global::Graphify.Testing.Synchronous.Complex root, global::Graphify.Testing.Synchronous.Child[] value)
                        {
                            global::System.Collections.Generic.IEnumerable<TResult> results = global::System.Linq.Enumerable.Empty<TResult>();

                            bool hasVisitors = _provider.HasVisitors(out global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child, TResult>> visitors);

                            int index = 0;

                            foreach (global::Graphify.Testing.Synchronous.Child element in value)
                            {
                                var child = new global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child(children, index, root, element);

                                if (hasVisitors)
                                {
                                    results = global::System.Linq.Enumerable.Concat(results, Invoke<global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child, TResult>(child, visitors));
                                }

                                results = global::System.Linq.Enumerable.Concat(results, NavigateChildrenChildAge<TResult>(child, root, element.Age));
                                results = global::System.Linq.Enumerable.Concat(results, NavigateChildrenChildName<TResult>(child, root, element.Name));

                                index++;
                            }

                            return results;
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ComplexNavigator.Children.Child.g.cs");

        public static readonly Generated NavigatorChildrenChildAge = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public sealed partial class ComplexNavigator
                    {
                        private global::System.Collections.Generic.IEnumerable<TResult> NavigateChildrenChildAge<TResult>(global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child child, global::Graphify.Testing.Synchronous.Complex root, int value)
                        {
                            global::System.Collections.Generic.IEnumerable<TResult> results = global::System.Linq.Enumerable.Empty<TResult>();
                            var age = new global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Age(child, root, value);

                            if (_provider.HasVisitors(out global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Age, TResult>> visitors))
                            {
                                results = global::System.Linq.Enumerable.Concat(results, Invoke<global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Age, TResult>(age, visitors));
                            }

                            return results;
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ComplexNavigator.Children.Child.Age.g.cs");

        public static readonly Generated NavigatorChildrenChildName = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public sealed partial class ComplexNavigator
                    {
                        private global::System.Collections.Generic.IEnumerable<TResult> NavigateChildrenChildName<TResult>(global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child child, global::Graphify.Testing.Synchronous.Complex root, string value)
                        {
                            global::System.Collections.Generic.IEnumerable<TResult> results = global::System.Linq.Enumerable.Empty<TResult>();
                            var name = new global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Name(child, root, value);

                            if (_provider.HasVisitors(out global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Name, TResult>> visitors))
                            {
                                results = global::System.Linq.Enumerable.Concat(results, Invoke<global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Name, TResult>(name, visitors));
                            }

                            results = global::System.Linq.Enumerable.Concat(results, NavigateChildrenChildNameLength<TResult>(name, root, value.Length));

                            return results;
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ComplexNavigator.Children.Child.Name.g.cs");

        public static readonly Generated NavigatorChildrenChildNameLength = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public sealed partial class ComplexNavigator
                    {
                        private global::System.Collections.Generic.IEnumerable<TResult> NavigateChildrenChildNameLength<TResult>(global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Name name, global::Graphify.Testing.Synchronous.Complex root, int value)
                        {
                            global::System.Collections.Generic.IEnumerable<TResult> results = global::System.Linq.Enumerable.Empty<TResult>();
                            var length = new global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Name.Length(name, root, value);

                            if (_provider.HasVisitors(out global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Name.Length, TResult>> visitors))
                            {
                                results = global::System.Linq.Enumerable.Concat(results, Invoke<global::Graphify.Testing.Synchronous.Complex.Graph.Children.Child.Name.Length, TResult>(length, visitors));
                            }

                            return results;
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ComplexNavigator.Children.Child.Name.Length.g.cs");

        public static readonly Generated NavigatorName = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public sealed partial class ComplexNavigator
                    {
                        private global::System.Collections.Generic.IEnumerable<TResult> NavigateName<TResult>(global::Graphify.Testing.Synchronous.Complex root, string value)
                        {
                            global::System.Collections.Generic.IEnumerable<TResult> results = global::System.Linq.Enumerable.Empty<TResult>();
                            var name = new global::Graphify.Testing.Synchronous.Complex.Graph.Name(root, value);

                            if (_provider.HasVisitors(out global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<global::Graphify.Testing.Synchronous.Complex.Graph.Name, TResult>> visitors))
                            {
                                results = global::System.Linq.Enumerable.Concat(results, Invoke<global::Graphify.Testing.Synchronous.Complex.Graph.Name, TResult>(name, visitors));
                            }

                            results = global::System.Linq.Enumerable.Concat(results, NavigateNameLength<TResult>(name, root, value.Length));

                            return results;
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ComplexNavigator.Name.g.cs");

        public static readonly Generated NavigatorNameLength = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public sealed partial class ComplexNavigator
                    {
                        private global::System.Collections.Generic.IEnumerable<TResult> NavigateNameLength<TResult>(global::Graphify.Testing.Synchronous.Complex.Graph.Name name, global::Graphify.Testing.Synchronous.Complex root, int value)
                        {
                            global::System.Collections.Generic.IEnumerable<TResult> results = global::System.Linq.Enumerable.Empty<TResult>();
                            var length = new global::Graphify.Testing.Synchronous.Complex.Graph.Name.Length(name, root, value);

                            if (_provider.HasVisitors(out global::System.Collections.Generic.IEnumerable<global::Graphify.Testing.Synchronous.IComplexVisitor<global::Graphify.Testing.Synchronous.Complex.Graph.Name.Length, TResult>> visitors))
                            {
                                results = global::System.Linq.Enumerable.Concat(results, Invoke<global::Graphify.Testing.Synchronous.Complex.Graph.Name.Length, TResult>(length, visitors));
                            }

                            return results;
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ComplexNavigator.Name.Length.g.cs");

        public static readonly Generated Registration = new(
            """
                namespace Graphify.Testing.Synchronous
                {
                    using global::Graphify;

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable disable
                    #endif

                    public static partial class ServiceCollectionExtensions
                    {
                        public static global::Microsoft.Extensions.DependencyInjection.IServiceCollection AddComplexNavigator(this global::Microsoft.Extensions.DependencyInjection.IServiceCollection services)
                        {
                            if (global::System.Object.ReferenceEquals(services, null))
                            {
                                throw new global::System.ArgumentNullException(nameof(services), "A service collection is required to register the navigator.");
                            }

                            _ = global::Microsoft.Extensions.DependencyInjection.ServiceCollectionServiceExtensions.AddSingleton<global::Graphify.Testing.Synchronous.IComplexNavigator>(
                                services, (global::System.IServiceProvider provider) => (global::Graphify.Testing.Synchronous.IComplexNavigator)provider.GetService(typeof(global::Graphify.Testing.Synchronous.ComplexNavigator)));

                            return global::Microsoft.Extensions.DependencyInjection.ServiceCollectionServiceExtensions.AddSingleton<global::Graphify.Testing.Synchronous.ComplexNavigator>(services);
                        }
                    }

                    #if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
                    #nullable restore
                    #endif
                }
                """,
            "Graphify.Testing.Synchronous.ServiceCollectionExtensions.AddComplexNavigator.g.cs");
    }
}