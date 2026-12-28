namespace Graphify.Testing
{
    internal sealed record NavigationSyntax(string Mode, string ReturnType, string Parameters, string Iteration, string Navigate)
    {
        public static NavigationSyntax For(bool asynchronous)
        {
            return asynchronous
                ? new NavigationSyntax(
                    "Asynchronous",
                    "IAsyncEnumerable<int>",
                    ", CancellationToken cancellationToken",
                    "await foreach",
                    "navigator.Navigate<int>(root, CancellationToken.None)")
                : new NavigationSyntax(
                    "Synchronous",
                    "IEnumerable<int>",
                    string.Empty,
                    "foreach",
                    "navigator.Navigate<int>(root)");
        }
    }
}