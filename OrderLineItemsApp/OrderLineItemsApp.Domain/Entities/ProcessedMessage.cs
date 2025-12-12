namespace OrderLineItemsApp.Domain.Entities
{
    /// <summary>
    /// Tracks processed message IDs to ensure idempotency in message consumption.
    /// Prevents duplicate processing of the same message.
    /// </summary>
    public class ProcessedMessage
    {
        /// <summary>
        /// Unique identifier for the message (from RabbitMQ or custom)
        /// </summary>
        public string MessageId { get; set; } = string.Empty;
        
        /// <summary>
        /// Type of message processed
        /// </summary>
        public string MessageType { get; set; } = string.Empty;
        
        /// <summary>
        /// When the message was processed (UTC)
        /// </summary>
        public DateTime ProcessedAtUtc { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// The order ID affected by this message
        /// </summary>
        public Guid OrderId { get; set; }
        
        /// <summary>
        /// Optional correlation ID for tracing
        /// </summary>
        public string? CorrelationId { get; set; }
        
        /// <summary>
        /// Status of processing
        /// </summary>
        public string Status { get; set; } = "Completed";
    }
}
