using System.Reflection;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Infrastructure.Persistance.Seeding
{
    public class DatabaseSeeder
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<DatabaseSeeder> _logger;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public DatabaseSeeder(AppDbContext dbContext, ILogger<DatabaseSeeder> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task MigrateAndSeedAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Applying database migrations...");
                await _dbContext.Database.MigrateAsync(cancellationToken);
                _logger.LogInformation("Database migrations applied successfully.");

                await SeedAllAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database migration and seeding failed: {Message}", ex.Message);
                throw;
            }
        }


        public async Task SeedAllAsync(CancellationToken cancellationToken = default)
        {
            await SeedOrderStatusesAsync(cancellationToken);
            await SeedCurrenciesAsync(cancellationToken);
            await SeedProductsAsync(cancellationToken);
            await SeedCustomersAsync(cancellationToken);
        }

        public async Task SeedOrderStatusesAsync(CancellationToken cancellationToken = default)
        {
            if (await _dbContext.OrderStatuses.AsNoTracking().AnyAsync(cancellationToken))
            {
                _logger.LogInformation("Order statuses already exist, skipping seed.");
                return;
            }

            _logger.LogInformation("Seeding order statuses...");
            var statuses = await LoadSeedDataAsync<List<OrderStatusSeedData>>("order-statuses.json", cancellationToken);
            
            if (statuses != null && statuses.Count > 0)
            {
                // Don't specify Id - let the database generate it (identity column)
                var statusEntities = statuses.Select(s => new OrderStatus
                {
                    Name = s.Name,
                    Description = s.Description,
                    DisplayOrder = s.DisplayOrder,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                _dbContext.OrderStatuses.AddRange(statusEntities);
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Seeded {Count} order statuses.", statusEntities.Count);
            }
        }

        public async Task SeedCurrenciesAsync(CancellationToken cancellationToken = default)
        {
            if (await _dbContext.Currencies.AsNoTracking().AnyAsync(cancellationToken))
            {
                _logger.LogInformation("Currencies already exist, skipping seed.");
                return;
            }

            _logger.LogInformation("Seeding currencies...");
            var currencies = await LoadSeedDataAsync<List<CurrencySeedData>>("currencies.json", cancellationToken);
            
            if (currencies != null && currencies.Count > 0)
            {
                // Don't specify Id - let the database generate it (identity column)
                var currencyEntities = currencies.Select(c => new Currency
                {
                    Code = c.Code,
                    Name = c.Name,
                    Symbol = c.Symbol,
                    CountryCode = c.CountryCode,
                    CountryName = c.CountryName,
                    IsActive = true
                }).ToList();

                _dbContext.Currencies.AddRange(currencyEntities);
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Seeded {Count} currencies.", currencyEntities.Count);
            }
        }

        public async Task SeedProductsAsync(CancellationToken cancellationToken = default)
        {
            if (await _dbContext.Products.AsNoTracking().AnyAsync(cancellationToken))
            {
                _logger.LogInformation("Products already exist, skipping seed.");
                return;
            }

            _logger.LogInformation("Seeding products...");
            var products = await LoadSeedDataAsync<List<ProductSeedData>>("products.json", cancellationToken);
            
            if (products != null && products.Count > 0)
            {
                var productEntities = products.Select(p => new Product
                {
                    Id = Guid.NewGuid(),
                    Sku = p.Sku,
                    Name = p.Name,
                    Description = p.Description,
                    UnitPrice = p.UnitPrice,
                    CurrencyCode = p.CurrencyCode
                }).ToList();

                _dbContext.Products.AddRange(productEntities);
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Seeded {Count} products.", productEntities.Count);
            }
        }

        public async Task SeedCustomersAsync(CancellationToken cancellationToken = default)
        {
            if (await _dbContext.Customers.AsNoTracking().AnyAsync(cancellationToken))
            {
                _logger.LogInformation("Customers already exist, skipping seed.");
                return;
            }

            _logger.LogInformation("Seeding customers...");
            var customers = await LoadSeedDataAsync<List<CustomerSeedData>>("customers.json", cancellationToken);
            
            if (customers != null && customers.Count > 0)
            {
                var customerEntities = customers.Select(c => new Customer
                {
                    Id = Guid.Parse(c.Id),
                    Name = c.Name,
                    Email = c.Email,
                    CountryCode = c.CountryCode,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                _dbContext.Customers.AddRange(customerEntities);
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Seeded {Count} customers.", customerEntities.Count);
            }
        }

        private async Task<T?> LoadSeedDataAsync<T>(string fileName, CancellationToken cancellationToken = default) where T : class
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = $"OrderLineItemsApi.Infrastructure.Persistance.Seeding.Data.{fileName}";

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
            {
                _logger.LogWarning("Seed data file not found: {FileName}", fileName);
                return null;
            }

            return await JsonSerializer.DeserializeAsync<T>(stream, _jsonOptions, cancellationToken);
        }

        #region Seed Data Classes
        
        private class OrderStatusSeedData
        {
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public int DisplayOrder { get; set; }
        }

        private class CurrencySeedData
        {
            public string Code { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Symbol { get; set; } = string.Empty;
            public string CountryCode { get; set; } = string.Empty;
            public string CountryName { get; set; } = string.Empty;
        }

        private class ProductSeedData
        {
            public string Sku { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public decimal UnitPrice { get; set; }
            public string CurrencyCode { get; set; } = string.Empty;
        }

        private class CustomerSeedData
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string CountryCode { get; set; } = string.Empty;
        }

        #endregion
    }
}
