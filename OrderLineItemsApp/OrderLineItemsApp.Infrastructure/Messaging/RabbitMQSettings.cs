namespace OrderLineItemsApp.Infrastructure.Messaging
{
    public class RabbitMQSettings
    {
        public string HostName { get; set; } = "localhost";
        public int Port { get; set; } = 5672;
        public string UserName { get; set; } = "guest";
        public string Password { get; set; } = "guest";
        public string VirtualHost { get; set; } = "/";
        public string QueueName { get; set; } = "order-created-queue";
        public string ExchangeName { get; set; } = "order-exchange";
        public string RoutingKey { get; set; } = "order.created";
        public string DeadLetterQueueName { get; set; } = "order-created-dlq";
        public string DeadLetterExchangeName { get; set; } = "order-exchange-dlq";
        public int RetryDelayMs { get; set; } = 5000;
        public int MaxRetryAttempts { get; set; } = 3;
        public ushort PrefetchCount { get; set; } = 1;
    }
}
