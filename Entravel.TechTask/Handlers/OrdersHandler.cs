using Entravel.TechTask.DataAccess;
using Entravel.TechTask.Domain;
using Entravel.TechTask.Extensions;
using Entravel.TechTask.Infrastructure;
using Entravel.TechTask.Models;
using Entravel.TechTask.Models.Requests;
using Entravel.TechTask.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Entravel.TechTask.Handlers;

public static class OrdersHandler
{
    public static async Task<IResult> GetAsync(Guid orderId,
                                               OrderDbContext context,
                                               CancellationToken cancellationToken)
    {
        var order = await context.Set<Order>()
            .Include(orderEntity => orderEntity.Items)
            .AsNoTracking()
            .SingleOrDefaultAsync(orderEntity => orderEntity.Id == orderId, cancellationToken);

        if (order is null)
            return Results.NotFound();

        var response = order.AsResponse();

        return Results.Ok(response);
    }

    public static async Task<IResult> CreateAsync([FromBody] CreateOrderRequest request,
                                                  OrderDbContext context,
                                                  IOrderQueuePublisher publisher,
                                                  CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
        {
            var error = "At least one item is required.";

            return Results.ValidationProblem([new(nameof(request.Items), [error])]);
        }

        var calculatedTotalAmount = request.Items.Sum(item => item.UnitPrice * item.Quantity);

        if (calculatedTotalAmount != request.TotalAmount)
        {
            var error = $"Provided total amount '{request.TotalAmount}' does not match calculated amount '{calculatedTotalAmount}'.";

            return Results.ValidationProblem([new(nameof(request.TotalAmount), [error])]);
        }

        var inventoryValidation = await ValidateInventoryAsync(request, context, cancellationToken);

        if (inventoryValidation.Errors.Count is not 0)
            return Results.ValidationProblem(inventoryValidation.Errors);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            Status = OrderStatus.Pending,
            TotalAmount = request.TotalAmount,
            CreatedAtUtc = DateTime.UtcNow,
            Items = request.Items.Select(item => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductSku = item.ProductSku,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };

        foreach (var orderItem in order.Items)
        {
            var inventoryItem = await context
                .Set<InventoryItem>()
                .SingleAsync(item => item.ProductSku == orderItem.ProductSku, cancellationToken);

            inventoryItem.AvailableQuantity -= orderItem.Quantity;
        }

        context.Set<Order>().Add(order);

        await context.SaveChangesAsync(cancellationToken);

        await publisher.PublishAsync(order.Id, cancellationToken);

        return Results.Accepted($"/api/orders/{order.Id}", new CreateOrderResponse(order.Id, order.Status.ToString()));
    }

    private static async Task<InventoryValidationResult> ValidateInventoryAsync(CreateOrderRequest request,
                                                                                OrderDbContext dbContext,
                                                                                CancellationToken cancellationToken)
    {
        Dictionary<string, string[]> errors = [];

        foreach (var item in request.Items)
        {
            var inventoryItem = await dbContext.Set<InventoryItem>()
                .AsNoTracking()
                .SingleOrDefaultAsync(inventoryEntity => inventoryEntity.ProductSku == item.ProductSku, cancellationToken);

            if (inventoryItem is null)
            {
                errors[item.ProductSku] =
                [
                    $"Inventory item '{item.ProductSku}' does not exist."
                ];

                continue;
            }

            if (inventoryItem.AvailableQuantity < item.Quantity)
            {
                errors[item.ProductSku] =
                [
                    $"Not enough inventory for '{item.ProductSku}'. Available: {inventoryItem.AvailableQuantity}."
                ];
            }
        }

        return new InventoryValidationResult(errors);
    }
}