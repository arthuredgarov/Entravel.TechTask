using Entravel.TechTask.DataAccess;
using Entravel.TechTask.Domain;
using Entravel.TechTask.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;

namespace Entravel.TechTask.Infrastructure;

public sealed class OrderProcessingWorker(IServiceProvider serviceProvider,
                                          ILogger<OrderProcessingWorker> logger,
                                          IOptions<RabbitOptions> options,
                                          OrderMetrics metrics) : BackgroundService
{
    private readonly RabbitOptions _options = options.Value;

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        ConnectionFactory factory = new()
        {
            HostName = _options.HostName,
            UserName = _options.UserName,
            Password = _options.Password
        };

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: _options.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        AsyncEventingBasicConsumer consumer =
            new(channel);

        consumer.ReceivedAsync += async (_, args) =>
        {
            try
            {
                var message =
                    JsonSerializer.Deserialize<OrderQueuedMessage>(
                        args.Body.ToArray());

                if (message is null)
                {
                    return;
                }

                await ProcessOrderAsync(
                    message.OrderId,
                    stoppingToken);

                await channel.BasicAckAsync(
                    args.DeliveryTag,
                    multiple: false,
                    cancellationToken: stoppingToken);
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Order processing failed.");

                await channel.BasicNackAsync(
                    args.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    cancellationToken: stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(
            queue: _options.QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(
                TimeSpan.FromSeconds(1),
                stoppingToken);
        }
    }

    private async Task ProcessOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        await using var scope = serviceProvider.CreateAsyncScope();

        var dbContext =
            scope.ServiceProvider.GetRequiredService<OrderDbContext>();

        var order = await dbContext.Set<Order>()
             .SingleOrDefaultAsync(
                 orderEntity => orderEntity.Id == orderId,
                 cancellationToken);

        if (order is null)
        {
            return;
        }

        await Task.Delay(
            TimeSpan.FromSeconds(3),
            cancellationToken);

        order.Status = OrderStatus.Processed;
        order.ProcessedAtUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        metrics.IncrementProcessedOrders();

        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("Order '{OrderId}' processed successfully. Total processed orders: {ProcessedOrders}.", order.Id, metrics.ProcessedOrders);
    }
}