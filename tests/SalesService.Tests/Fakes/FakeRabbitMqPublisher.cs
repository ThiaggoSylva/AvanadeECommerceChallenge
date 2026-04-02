using Shared.Messaging;

namespace SalesService.Tests.Fakes;

public sealed class FakeRabbitMqPublisher : IRabbitMqPublisher
{
    public int PublishCount { get; private set; }

    public Task PublishAsync<T>(T message, string routingKey, CancellationToken cancellationToken = default)
    {
        PublishCount++;
        return Task.CompletedTask;
    }
}
