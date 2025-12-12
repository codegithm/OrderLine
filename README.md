# OrderLine Setup Guide

## Quick Start

```bash
git clone <repository-url>
cd OrderLine
docker-compose up -d --build
```

Wait about 1-2 minutes for services to start, then open:

- **Frontend**: http://localhost:3001
- **API Docs**: http://localhost:5000/swagger
- **RabbitMQ**: http://localhost:15672 (guest/guest)

---

## Configuration

Default settings work out of the box. For custom config, create `.env` in root:

```env
SA_PASSWORD=YourStrong@Passw0rd
NEXT_PUBLIC_AZURE_AD_CLIENT_ID=your-client-id
NEXT_PUBLIC_AZURE_AD_TENANT_ID=your-tenant-id
```

The API handles database setup automatically - creates `OrderLineItemsDb`, runs migrations, and seeds test data.

---

## API Endpoints

### Orders

- `GET /api/orders` - List orders (paginated)
- `GET /api/orders/{id}` - Get single order
- `POST /api/orders` - Create order
- `PUT /api/orders/{id}/status` - Update status
- `POST /api/orders/{id}/line-items` - Add items

### Customers

- `GET /api/customers` - List all
- `GET /api/customers/{id}` - Get by ID
- `POST /api/customers` - Create

### Products

- `GET /api/products` - List (paginated)
- `GET /api/products/{id}` - Get by ID
- `GET /api/products/sku/{sku}` - Get by SKU

### Reference Data

- `GET /api/currencies` - List currencies
- `GET /api/statuses` - List order statuses

### Example Request

```bash
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "15ea5e8f-46c0-43ba-ac49-43f5f6f6e3e7",
    "currencyCode": "ZAR",
    "lineItems": [
      { "productSku": "LAPTOP-001", "quantity": 1, "unitPrice": 15999.99 }
    ]
  }'
```

---

## Troubleshooting

**View logs:**

```bash
docker logs orderline-api --tail 50
docker logs orderline-worker --tail 50
```

**Orders stuck on Pending?** Check the worker logs or RabbitMQ queue at http://localhost:15672

**Reset everything:**

```bash
docker-compose down -v
docker-compose up -d --build
```

---

## Local Development

```bash
# API
cd OrderLineItemsApi && dotnet run --project OrderLineItemsApi.Api

# Worker
cd OrderLineItemsApp && dotnet run --project OrderLineItemsApp.Worker

# Frontend
cd OrderLineItems && npm install && npm run dev
```

---

## Tech Stack

- .NET 8, EF Core 9, AutoMapper
- Next.js 14, React, TanStack Query, Tailwind
- SQL Server 2022, RabbitMQ
- Docker Compose
