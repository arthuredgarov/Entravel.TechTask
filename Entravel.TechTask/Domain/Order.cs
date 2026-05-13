namespace Entravel.TechTask.Domain;

public sealed class Order
{
    public Guid Id { get; set; }

    public string CustomerId { get; set; }

    public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? ProcessedAtUtc { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];
}