using Entravel.TechTask.Domain;
using Entravel.TechTask.Models.Responses;

namespace Entravel.TechTask.Extensions;

internal static class Mappings
{
    public static OrderDetailsResponse AsResponse(this Order order)
    {
        var orderId = order.Id;
        var customerId = order.CustomerId;
        var totalAmount = order.TotalAmount;
        var status = order.Status.ToString();
        var created = order.CreatedAtUtc;
        var processed = order.ProcessedAtUtc;

        var items = order.Items.Select(item => item.AsResponse()).ToList();

        return new(orderId, customerId, totalAmount, status, created, processed)
        {
            Items = items
        };
    }

    public static OrderItemResponse AsResponse(this OrderItem item)
    {
        var sku = item.ProductSku;
        var quantity = item.Quantity;
        var price = item.UnitPrice;

        return new(sku, quantity, price);
    }
}