namespace Entravel.TechTask.Infrastructure;

public interface IOrderQueuePublisher
{
    Task PublishAsync(Guid orderId, CancellationToken cancellationToken);
}