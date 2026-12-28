namespace Graphify.Compatibility
{
    internal static class Program
    {
        private static void Main()
        {
            var order = new Order { Quantity = 3 };
            var navigator = new OrderNavigator(new QuantityVisitor(order));
            int quantity = navigator
                .Navigate<int>(order)
                .Single();

            if (quantity != order.Quantity)
            {
                throw new InvalidOperationException("The generated navigator returned the wrong quantity.");
            }
        }
    }

    [Graphify(Mode = Modes.Synchronous)]
    public sealed partial class Order
    {
        public int Quantity { get; init; }
    }

    internal sealed class QuantityVisitor(Order order) : IServiceProvider, IOrderVisitor<Order.Graph.Quantity, int>
    {
        public object? GetService(Type serviceType)
        {
            return serviceType == typeof(IEnumerable<IOrderVisitor<Order.Graph.Quantity, int>>)
                ? new[] { this }
                : default;
        }

        public IEnumerable<int> Observe(Order.Graph.Quantity instance)
        {
            if (!ReferenceEquals(instance.Root, order))
            {
                throw new InvalidOperationException("The generated quantity node has the wrong root.");
            }

            return [instance.Value];
        }
    }
}