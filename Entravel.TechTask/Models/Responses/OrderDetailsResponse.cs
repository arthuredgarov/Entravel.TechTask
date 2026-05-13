namespace Entravel.TechTask.Models.Responses;

public sealed record OrderDetailsResponse(Guid OrderId, string CustomerId, decimal TotalAmount, string Status, DateTime CreatedAtUtc, DateTime? ProcessedAtUtc)
{
    public IReadOnlyList<OrderItemResponse>? Items { get; set; }
}