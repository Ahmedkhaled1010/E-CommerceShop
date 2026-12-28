namespace Ordering.Domain.Models
{
    public class OrderItem : Entity<OrderItemId>
    {
        public OrderItem(ProductId productId, OrderId orderId, int quantity, decimal price)
        {
            Id = OrderItemId.Of(Guid.NewGuid());
            ProductId = productId;
            OrderId = orderId;
            Quantity = quantity;
            Price = price;
        }

        public ProductId ProductId { get; private set; } = default!;
        public OrderId OrderId { get; private set; } = default!;
        public int Quantity { get; private set; } = default!;
        public decimal Price { get; private set; } = default!;
    }
}
