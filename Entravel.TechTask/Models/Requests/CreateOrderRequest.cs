namespace Entravel.TechTask.Models.Requests;

public sealed record CreateOrderRequest(string CustomerId, decimal TotalAmount)
{
    public List<CreateOrderItemRequest> Items { get; set; } = [];
}