# OrderLineItems Frontend

Next.js frontend for the Order Management System. Supports Microsoft Entra ID authentication and all SADC region currencies.

## Setup

```bash
npm install
npm run dev
```

Open http://localhost:3000

### Environment

Create `.env.local`:

```env
NEXT_PUBLIC_API_URL=http://localhost:5000
NEXT_PUBLIC_AZURE_AD_CLIENT_ID=your-client-id
NEXT_PUBLIC_AZURE_AD_TENANT_ID=your-tenant-id
NEXT_PUBLIC_AZURE_AD_REDIRECT_URI=http://localhost:3000
NEXT_PUBLIC_AZURE_AD_API_SCOPE=api://your-client-id/access_as_user
```

## Docker

```bash
# With docker-compose (recommended)
docker-compose up -d

# Standalone
docker build -t orderlineitems-frontend .
docker run -p 3000:3000 orderlineitems-frontend
```

## Structure

```
src/
├── app/              # Pages (dashboard, customers, orders)
├── components/       # Auth, layout, providers
├── hooks/            # useCustomers, useOrders, etc.
├── lib/api/          # Axios client with auth
└── types/            # TypeScript definitions
```

## Tech

- Next.js 14, TypeScript, Tailwind CSS
- MSAL for Azure AD auth
- TanStack Query for data fetching
- Axios with automatic token injection
