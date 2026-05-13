namespace Entravel.TechTask.Models.Requests;

public sealed record CreateOrderItemRequest(string ProductSku, int Quantity, decimal UnitPrice);