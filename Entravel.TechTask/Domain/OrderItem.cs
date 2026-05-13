namespace Entravel.TechTask.Domain;

public sealed class OrderItem
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public string ProductSku { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
}