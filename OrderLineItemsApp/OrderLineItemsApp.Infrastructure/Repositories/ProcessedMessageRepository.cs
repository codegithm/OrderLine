using Microsoft.EntityFrameworkCore;
using OrderLineItemsApp.Application.Interfaces;
using OrderLineItemsApp.Domain.Entities;
using OrderLineItemsApp.Infrastructure.Persistence;

namespace OrderLineItemsApp.Infrastructure.Repositories
{
    public class ProcessedMessageRepository : IProcessedMessageRepository
    {
        private readonly WorkerDbContext _context;

        public ProcessedMessageRepository(WorkerDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsMessageProcessedAsync(string messageId, CancellationToken cancellationToken = default)
        {
            return await _context.ProcessedMessages
                .AnyAsync(m => m.MessageId == messageId, cancellationToken);
        }

        public async Task MarkMessageAsProcessedAsync(
            string messageId, 
            string messageType, 
            Guid orderId, 
            string? correlationId = null, 
            CancellationToken cancellationToken = default)
        {
            var processedMessage = new ProcessedMessage
            {
                MessageId = messageId,
                MessageType = messageType,
                OrderId = orderId,
                CorrelationId = correlationId,
                ProcessedAtUtc = DateTime.UtcNow,
                Status = "Completed"
            };

            _context.ProcessedMessages.Add(processedMessage);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
