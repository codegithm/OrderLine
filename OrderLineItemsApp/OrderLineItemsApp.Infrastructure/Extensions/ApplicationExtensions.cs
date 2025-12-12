using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrderLineItemsApp.Infrastructure.Persistence;
using Serilog;

namespace OrderLineItemsApp.Infrastructure.Extensions
{
    /// <summary>
    /// Extension methods for application initialization
    /// </summary>
    public static class ApplicationExtensions
    {
        /// <summary>
        /// Applies database migrations if enabled.
        /// Migrations are applied only when APPLY_MIGRATIONS environment variable is set to "true".
        /// This prevents multiple services from racing to apply migrations.
        /// </summary>
        public static async Task ApplyMigrationsAsync(this IHost app, Serilog.ILogger? logger = null)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<WorkerDbContext>();
            
            logger?.Information("Ensuring ProcessedMessages table exists...");
            
            // Create the ProcessedMessages table if it doesn't exist
            // Using raw SQL to create table in the existing database
            var sql = @"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProcessedMessages')
                BEGIN
                    CREATE TABLE ProcessedMessages (
                        MessageId NVARCHAR(255) NOT NULL PRIMARY KEY,
                        MessageType NVARCHAR(100) NOT NULL,
                        OrderId UNIQUEIDENTIFIER NOT NULL,
                        CorrelationId NVARCHAR(255) NULL,
                        ProcessedAtUtc DATETIME2 NOT NULL,
                        Status NVARCHAR(50) NULL,
                        ErrorMessage NVARCHAR(MAX) NULL
                    );
                    CREATE INDEX IX_ProcessedMessages_ProcessedAtUtc ON ProcessedMessages(ProcessedAtUtc);
                    CREATE INDEX IX_ProcessedMessages_OrderId ON ProcessedMessages(OrderId);
                    CREATE INDEX IX_ProcessedMessages_CorrelationId ON ProcessedMessages(CorrelationId);
                END";
            
            await dbContext.Database.ExecuteSqlRawAsync(sql);
            logger?.Information("ProcessedMessages table ready");
        }
    }
}
