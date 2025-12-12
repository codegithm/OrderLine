using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrderLineItemsApi.Infrastructure.Persistance.Seeding;

namespace OrderLineItemsApi.Infrastructure.Extensions
{
    public static class ApplicationExtensions
    {
        public static async Task ApplyMigrationsAndSeedAsync(this IHost app)
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            var isDevelopment = environment.Equals("Development", StringComparison.OrdinalIgnoreCase);
            var applyMigrationsEnv = Environment.GetEnvironmentVariable("APPLY_MIGRATIONS");
            var applyMigrations = isDevelopment || 
                (applyMigrationsEnv?.Equals("true", StringComparison.OrdinalIgnoreCase) ?? false);

            if (!applyMigrations)
            {
                return;
            }

            using var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
            await seeder.MigrateAndSeedAsync();
        }
    }
}
