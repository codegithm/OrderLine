using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OrderLineItemsApi.Infrastructure.Persistance;
using System.Text.Json;

namespace OrderLineItemsApi.Infrastructure.Messaging
{
    public class OutboxProcessorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OutboxProcessorService> _logger;
        private readonly RabbitMQSettings _settings;
        private readonly TimeSpan _processingInterval = TimeSpan.FromSeconds(5);

        public OutboxProcessorService(
            IServiceProvider serviceProvider,
            ILogger<OutboxProcessorService> logger,
            IOptions<RabbitMQSettings> settings)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _settings = settings.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("OutboxProcessorService started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessOutboxMessagesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing outbox messages");
                }

                await Task.Delay(_processingInterval, stoppingToken);
            }

            _logger.LogInformation("OutboxProcessorService stopped");
        }

        private async Task ProcessOutboxMessagesAsync(CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var publisher = scope.ServiceProvider.GetRequiredService<IMessagePublisher>();

            // Get unprocessed messages
            var messages = await dbContext.OutboxMessages
                .Where(m => m.ProcessedAtUtc == null && m.RetryCount < 3)
                .OrderBy(m => m.OccurredAtUtc)
                .Take(100)
                .ToListAsync(cancellationToken);

            if (!messages.Any())
                return;

            _logger.LogInformation("Processing {Count} outbox messages", messages.Count);

            foreach (var message in messages)
            {
                try
                {
                    // Publish to RabbitMQ
                    var routingKey = message.Type == "OrderCreated" ? _settings.RoutingKey : "order.unknown";
                    
                    var payload = JsonSerializer.Deserialize<object>(message.Payload);
                    await publisher.PublishAsync(payload, routingKey, message.AggregateId.ToString());

                    // Mark as processed
                    message.ProcessedAtUtc = DateTime.UtcNow;
                    message.ErrorMessage = null;

                    _logger.LogInformation(
                        "Successfully published outbox message. Id: {Id}, Type: {Type}, AggregateId: {AggregateId}",
                        message.Id,
                        message.Type,
                        message.AggregateId);
                }
                catch (Exception ex)
                {
                    message.RetryCount++;
                    message.ErrorMessage = ex.Message;

                    _logger.LogError(ex,
                        "Failed to publish outbox message. Id: {Id}, Type: {Type}, RetryCount: {RetryCount}",
                        message.Id,
                        message.Type,
                        message.RetryCount);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
