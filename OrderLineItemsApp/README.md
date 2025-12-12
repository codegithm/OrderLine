# OrderLineItemsApp Worker

Background service that processes order events from RabbitMQ. When a new order is created in the API, this worker picks it up and updates the order status.

## How it works

1. API creates order → publishes event to RabbitMQ
2. Worker consumes event from queue
3. Worker calls API to update order status to "Completed"
4. Message is acknowledged

Idempotency is handled via a `ProcessedMessages` table - duplicate messages are skipped.

## Project Structure

```
OrderLineItemsApp.Domain/          # Events and entities
OrderLineItemsApp.Application/     # Business logic
OrderLineItemsApp.Infrastructure/  # EF Core, RabbitMQ, HTTP client
OrderLineItemsApp.Worker/          # Entry point
```

## Running

```bash
# With Docker (recommended)
docker-compose up --build

# Locally
cd OrderLineItemsApp.Worker
dotnet run
```

## Config

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=OrderLineItemsWorkerDb;..."
  },
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "QueueName": "order-created-queue"
  },
  "OrderApi": {
    "BaseUrl": "http://localhost:5000"
  }
}
```

## Migrations

```bash
# Create migration
dotnet ef migrations add <Name> --project OrderLineItemsApp.Infrastructure --startup-project OrderLineItemsApp.Worker

# Apply
dotnet ef database update --project OrderLineItemsApp.Infrastructure --startup-project OrderLineItemsApp.Worker
```

## Monitoring

- RabbitMQ UI: http://localhost:15672 (guest/guest)
- Logs: Console output + `logs/worker-*.txt`

Failed messages after retries go to `order-created-dlq` for inspection.
