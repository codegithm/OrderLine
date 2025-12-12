1. Async/await in ASP.NET Core
   Async/await is about freeing up threads during I/O. In a web API, you almost always want async for database calls, HTTP requests, or file I/O. That way, the request thread isn’t blocked and the server can handle more concurrent requests.
   Task.Run? Rarely. It’s only useful if you have CPU bound work that you want to push off the request thread. For I/O bound work, Task.Run just adds overhead and doesn’t help throughput.

2. Minimal APIs vs Controllers

- Minimal APIs: Great for small services or microservices. Less ceremony, quick to spin up, and easy to read when you only have a handful of endpoints.
- Controllers: Better when the API grows. You get conventions, filters, versioning, and separation of concerns. Easier for large teams to maintain.
  My preference: Minimal APIs for internal tools or prototypes; controllers for public facing or complex APIs.

3. EF Core Tracking vs AsNoTracking

- Tracking: Use when you plan to update entities, EF will detect changes and generate SQL.
- AsNoTracking: Use for read-only queries, especially lists, because it’s faster and uses less memory.
  Optimistic concurrency: Add a RowVersion column (timestamp) and mark it as a concurrency token. EF will include it in the WHERE clause during updates. If someone else changed the row, you’ll get a DbUpdateConcurrencyException. Catch it, reload, and decide whether the client wins, the store wins, or you merge.

4. Validation

- DTO validation: Check input shape (required fields, ranges, regex).
- Domain validation: Enforce business rules and invariants inside your domain model.
- Database constraints: Safety net for uniqueness and referential integrity.
  FluentValidation vs manual: FluentValidation is cleaner and testable for DTOs. Manual checks belong in domain logic where rules are tied to business meaning.

5. Exception handling and Problem Details
   Use a global exception-handling middleware.
   Error contracts should be consistent: include type, title, status, detail, and a correlation ID. Add errors for field-level validation. Keep internal stack traces out of the response.

6. REST search endpoints vs GraphQL

- REST search: Use query params for filters, sort, and pagination. Return metadata like total count and links for next/prev.
- GraphQL: Prefer when clients need flexible queries or nested data. Avoids over-fetching/under-fetching.

7. Security with Entra and JWT
   Validate JWTs with Microsoft.Identity.Web. It wires up issuer, audience, and signature checks.
   Map roles and claims to policies. Use [Authorize(Policy="...")] for fine-grained control.
   Keep access tokens short-lived (e.g., 60 minutes). Use refresh tokens for longer sessions.
   Scopes are for delegated access; roles are for app-level authorization.

8. RabbitMQ messaging

- Exchange types: Direct (exact match), Fanout (broadcast), Topic (pattern-based), Headers (match headers).
- Durability: Make queues and exchanges durable, and mark messages persistent.
- At-least-once delivery: Use publisher confirms and manual consumer acks.
- Idempotency: Include unique IDs in messages and keep a deduplication store.
- Outbox pattern: Use when you need DB changes and message publishing to be atomic. Write events to an outbox table in the same transaction, then publish them asynchronously.

9. React + TypeScript state management

- Context: Good for small global state like theme or current user.
- Redux Toolkit: Best for complex state across features, with debugging and middleware.
- SWR/RTK Query: Ideal for server state caching, revalidation, and auto-fetching.
  Type safety: Generate TS types from OpenAPI or use Zod to validate responses at runtime. That way, your frontend stays in sync with backend contracts.

10. Testing and CI

- Unit tests: Pure domain logic, validators, small functions. Fast and isolated.
- Integration tests: Database queries, API endpoints, authentication, messaging. Use Testcontainers or in-memory test servers.
- E2E tests: Full user flows with Playwright or Cypress. Keep them minimal but cover critical paths.
  CI gates: Run tests, enforce coverage thresholds, linting, static analysis, and security scans. Fail builds on vulnerabilities or style violations. Add smoke tests after deploy.
