namespace Shared.Messaging;

public sealed class RabbitMqSettings
{
    public const string SectionName = "RabbitMQ";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
    public string ExchangeName { get; set; } = "ecommerce.events";
    public string QueueName { get; set; } = "inventory.stock.decrement";
    public string RoutingKey { get; set; } = "sales.order.confirmed";
}
