using Microsoft.Extensions.Options;
using OrderLineItemsApp.Application.Interfaces;
using OrderLineItemsApp.Domain.Events;
using OrderLineItemsApp.Infrastructure.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace OrderLineItemsApp.Worker.Services
{
    /// <summary>
    /// Background worker that consumes OrderCreated events from RabbitMQ
    /// </summary>
    public class OrderConsumerWorker : BackgroundService
    {
        private readonly ILogger<OrderConsumerWorker> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly RabbitMQSettings _settings;
        private IConnection? _connection;
        private IModel? _channel;

        public OrderConsumerWorker(
            ILogger<OrderConsumerWorker> logger,
            IServiceProvider serviceProvider,
            IOptions<RabbitMQSettings> settings)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _settings = settings.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("OrderConsumerWorker starting...");

            // Wait a bit for RabbitMQ to be ready
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

            try
            {
                InitializeRabbitMQ();
                StartConsuming(stoppingToken);

                // Keep the worker running
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("OrderConsumerWorker is stopping due to cancellation");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in OrderConsumerWorker");
                throw;
            }
        }

        private void InitializeRabbitMQ()
        {
            _logger.LogInformation("Connecting to RabbitMQ at {HostName}:{Port}", _settings.HostName, _settings.Port);

            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password,
                VirtualHost = _settings.VirtualHost,
                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(10),
                RequestedHeartbeat = TimeSpan.FromSeconds(60),
                DispatchConsumersAsync = true
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Declare exchange
            _channel.ExchangeDeclare(
                exchange: _settings.ExchangeName,
                type: ExchangeType.Topic,
                durable: true,
                autoDelete: false);

            // Declare dead letter exchange and queue
            _channel.ExchangeDeclare(
                exchange: _settings.DeadLetterExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false);

            _channel.QueueDeclare(
                queue: _settings.DeadLetterQueueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            _channel.QueueBind(
                queue: _settings.DeadLetterQueueName,
                exchange: _settings.DeadLetterExchangeName,
                routingKey: _settings.RoutingKey);

            // Declare main queue with DLX
            var queueArgs = new Dictionary<string, object>
            {
                { "x-dead-letter-exchange", _settings.DeadLetterExchangeName },
                { "x-dead-letter-routing-key", _settings.RoutingKey }
            };

            _channel.QueueDeclare(
                queue: _settings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: queueArgs);

            _channel.QueueBind(
                queue: _settings.QueueName,
                exchange: _settings.ExchangeName,
                routingKey: _settings.RoutingKey);

            // Set QoS - process one message at a time
            _channel.BasicQos(prefetchSize: 0, prefetchCount: _settings.PrefetchCount, global: false);

            _logger.LogInformation("RabbitMQ connection established and queue configured: {QueueName}", _settings.QueueName);
        }

        private void StartConsuming(CancellationToken stoppingToken)
        {
            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.Received += async (model, ea) =>
            {
                var messageId = ea.BasicProperties.MessageId ?? Guid.NewGuid().ToString();
                var correlationId = ea.BasicProperties.CorrelationId ?? Guid.NewGuid().ToString();

                using var scope = _logger.BeginScope(new Dictionary<string, object>
                {
                    ["MessageId"] = messageId,
                    ["CorrelationId"] = correlationId
                });

                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    _logger.LogInformation("Received message from queue: {QueueName}", _settings.QueueName);

                    // Check idempotency
                    using var serviceScope = _serviceProvider.CreateScope();
                    var processedMessageRepo = serviceScope.ServiceProvider.GetRequiredService<IProcessedMessageRepository>();

                    if (await processedMessageRepo.IsMessageProcessedAsync(messageId, stoppingToken))
                    {
                        _logger.LogWarning("Message already processed (idempotent). Acknowledging and skipping.");
                        _channel?.BasicAck(ea.DeliveryTag, false);
                        return;
                    }

                    // Deserialize event
                    var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(message, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (orderEvent == null)
                    {
                        _logger.LogError("Failed to deserialize OrderCreatedEvent. Message: {Message}", message);
                        _channel?.BasicNack(ea.DeliveryTag, false, false); // Send to DLQ
                        return;
                    }

                    // Process the order
                    var orderProcessor = serviceScope.ServiceProvider.GetRequiredService<IOrderProcessor>();
                    await orderProcessor.ProcessOrderCreatedAsync(orderEvent, stoppingToken);

                    // Mark as processed
                    await processedMessageRepo.MarkMessageAsProcessedAsync(
                        messageId,
                        "OrderCreated",
                        orderEvent.OrderId,
                        correlationId,
                        stoppingToken);

                    // Acknowledge the message
                    _channel?.BasicAck(ea.DeliveryTag, false);
                    
                    _logger.LogInformation("Successfully processed and acknowledged message");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message. Message will be retried or sent to DLQ.");
                    
                    // Reject and requeue (RabbitMQ will handle retry logic and DLQ via TTL/max-length)
                    _channel?.BasicNack(ea.DeliveryTag, false, false);
                }
            };

            _channel.BasicConsume(
                queue: _settings.QueueName,
                autoAck: false,
                consumer: consumer);

            _logger.LogInformation("Started consuming messages from queue: {QueueName}", _settings.QueueName);
        }

        public override void Dispose()
        {
            _logger.LogInformation("OrderConsumerWorker is disposing resources");
            _channel?.Close();
            _channel?.Dispose();
            _connection?.Close();
            _connection?.Dispose();
            base.Dispose();
        }
    }
}
