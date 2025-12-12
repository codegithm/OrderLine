using Microsoft.EntityFrameworkCore;
using OrderLineItemsApp.Domain.Entities;

namespace OrderLineItemsApp.Infrastructure.Persistence
{
    public class WorkerDbContext : DbContext
    {
        public WorkerDbContext(DbContextOptions<WorkerDbContext> options)
            : base(options) { }

        public DbSet<ProcessedMessage> ProcessedMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ProcessedMessage configuration
            modelBuilder.Entity<ProcessedMessage>(entity =>
            {
                entity.HasKey(e => e.MessageId);
                entity.Property(e => e.MessageId).HasMaxLength(255).IsRequired();
                entity.Property(e => e.MessageType).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.HasIndex(e => e.ProcessedAtUtc);
                entity.HasIndex(e => e.OrderId);
                entity.HasIndex(e => e.CorrelationId);
            });
        }
    }
}
