namespace Entravel.TechTask.Models.Responses;

public sealed record OrderItemResponse(string ProductSku, int Quantity, decimal UnitPrice);