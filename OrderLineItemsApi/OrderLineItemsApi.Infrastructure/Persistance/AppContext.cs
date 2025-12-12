using Microsoft.EntityFrameworkCore;
using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Infrastructure.Persistance
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLineItem> OrderLineItems { get; set; }
        public DbSet<OutboxMessage> OutboxMessages { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Currency> Currencies { get; set; }

        protected override void OnModelCreating(ModelBuilder b)
        {
            // Order configuration
            b.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
            b.Entity<Order>().Property(o => o.CurrencyCode).HasMaxLength(3).IsUnicode(false);
            b.Entity<Order>().Property(o => o.RowVersion).IsRowVersion();
            b.Entity<Order>().HasIndex(o => new { o.CustomerId, o.Status, o.CreatedAt });
            
            // OrderLineItem configuration
            b.Entity<OrderLineItem>().Property(li => li.UnitPrice).HasPrecision(18, 2);
            
            // OutboxMessage configuration
            b.Entity<OutboxMessage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AggregateType).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Type).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Payload).HasColumnType("NVARCHAR(MAX)").IsRequired();
                entity.HasIndex(e => new { e.ProcessedAtUtc, e.OccurredAtUtc })
                    .HasDatabaseName("IX_OutboxMessages_ProcessedAt_OccurredAt");
                entity.HasIndex(e => e.AggregateId);
            });

            // OrderStatus configuration
            b.Entity<OrderStatus>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(200);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Product configuration
            b.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Sku).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
                entity.Property(e => e.CurrencyCode).HasMaxLength(3).IsUnicode(false);
                entity.HasIndex(e => e.Sku).IsUnique();
            });

            // Currency configuration
            b.Entity<Currency>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).HasMaxLength(3).IsUnicode(false).IsRequired();
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Symbol).HasMaxLength(10);
                entity.Property(e => e.CountryCode).HasMaxLength(2).IsUnicode(false).IsRequired();
                entity.Property(e => e.CountryName).HasMaxLength(100);
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.CountryCode);
            });
        }

    }
}
