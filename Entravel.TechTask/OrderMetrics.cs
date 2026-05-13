namespace Entravel.TechTask;

public sealed class OrderMetrics
{
    private long _processedOrders;

    public long ProcessedOrders
        => _processedOrders;

    public void IncrementProcessedOrders()
        => Interlocked.Increment(ref _processedOrders);
}