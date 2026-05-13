namespace Entravel.TechTask.Options;

public sealed record RabbitOptions(string HostName, string QueueName, string UserName, string Password)
{
    public const string SectionName = "RabbitMq";
}