# Wolverine + Marten Event Sourcing Example

Companion code for the article **[Event Sourcing in Practice: Marten and Wolverine Working Together](https://bradjolicoeur.com/article/marten-event-sourcing-wolverine)**.

This example demonstrates the Marten + Wolverine integration using an order management domain: orders move through states (placed → validated → fulfilled → completed), each state change is an immutable event, and projections build read models from those events.

## What's in Here

| Concept | Where to look |
|---|---|
| Domain aggregate with Apply methods | `src/OrderManagement.Api/Domain/Order.cs` |
| Domain events (immutable records) | `src/OrderManagement.Api/Domain/Events.cs` |
| New stream via `IStartStream` side effect | `src/OrderManagement.Api/Endpoints/PlaceOrderEndpoint.cs` |
| `[AggregateHandler]` — load, mutate, append | `src/OrderManagement.Api/Handlers/ValidateOrderHandler.cs` |
| Cascading a message alongside an event | `src/OrderManagement.Api/Handlers/FulfillOrderHandler.cs` |
| Inline projection (always consistent) | `src/OrderManagement.Api/Projections/OrderSummaryProjection.cs` |
| Async projection (background daemon) | `src/OrderManagement.Api/Projections/OrderTimelineProjection.cs` |
| HTTP endpoints (command + query) | `src/OrderManagement.Api/Endpoints/` |
| Marten + Wolverine wiring | `src/OrderManagement.Api/Program.cs` |
| Aggregate unit tests (no database) | `tests/OrderManagement.Tests/Domain/OrderAggregateTests.cs` |
| REST client walkthrough | `order-management.http` |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) — used by Aspire to spin up the PostgreSQL container

## Running the Example

**1. Start everything via Aspire:**

```bash
dotnet run --project AppHost
```

Aspire starts a PostgreSQL container automatically and launches the API. The Aspire dashboard opens in your browser and shows live logs, traces, and resource health.

**2. Open Swagger UI:**

The Aspire dashboard shows the API's assigned port. Open `https://localhost:{port}/swagger` to explore the endpoints.

**3. Run the unit tests (no database required):**

```bash
dotnet test tests/OrderManagement.Tests
```

## Trying It Out

A [`order-management.http`](./order-management.http) file is included at the repo root for the [VS Code REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension. It walks through the full order lifecycle — place, validate, fulfill, complete, and cancel — with the `orderId` automatically extracted from the step 1 response (no copy/paste needed).

Update `@host` at the top of the file to match the port shown in the Aspire dashboard, then run the requests top-to-bottom.

Alternatively, the Swagger UI exposes all endpoints. A typical order lifecycle:

```
POST /api/orders
  { "customerId": "...", "total": 149.99 }
  → returns orderId

POST /api/orders/{orderId}/validate

POST /api/orders/{orderId}/fulfill
  { "trackingNumber": "TRACK-ABC123" }

POST /api/orders/{orderId}/complete
```

Query the read models:

```
GET /api/orders/{orderId}           → OrderSummary (inline projection, always current)
GET /api/orders/{orderId}/timeline  → OrderTimeline (async projection, slight lag)
GET /api/orders/{orderId}/events    → raw event stream
```

## Key Concepts

### `IntegrateWithWolverine()`

This single call wires Wolverine's durable outbox into Marten's PostgreSQL database. Events appended to Marten and messages published through Wolverine commit in the same transaction. See `FulfillOrderHandler` for an example where both happen atomically.

### `[AggregateHandler]`

Wolverine finds the event stream using the `OrderId` property on the command (convention: `{AggregateName}Id`), replays events to reconstruct the aggregate, calls your handler, and appends the returned event. Your handler contains only business logic — no infrastructure.

### Inline vs. Async Projections

- **Inline** (`OrderSummaryProjection`): runs synchronously during `SaveChangesAsync`. The read model is always consistent with the event stream.
- **Async** (`OrderTimelineProjection`): runs in Wolverine's background daemon. Small lag after write; doesn't slow down command processing.

### `AutoApplyTransactions()`

Configured in `Program.cs` — Wolverine automatically calls `SaveChangesAsync` after any handler that uses `IDocumentSession`. Without this, session writes are silently dropped unless you call it explicitly.

## Database CLI

JasperFx provides a CLI for schema management. With the API stopped:

```bash
cd src/OrderManagement.Api

# Apply schema changes (migrations)
dotnet run -- db-apply

# Show what Marten would create/change
dotnet run -- db-assert

# Describe all registered projections and handlers
dotnet run -- describe
```

## Project Structure

```
AppHost/
  AppHost.cs                  — Aspire orchestration (PostgreSQL + API)
ServiceDefaults/
  Extensions.cs               — shared Aspire defaults (telemetry, health checks)
src/
  OrderManagement.Api/
    Domain/
      Events.cs               — domain events (immutable records)
      Order.cs                — aggregate with Apply methods + business rules
    Handlers/
      PlaceOrderEndpoint.cs   — HTTP POST, starts new event stream
      ValidateOrderHandler.cs — [AggregateHandler]
      FulfillOrderHandler.cs  — [AggregateHandler] + cascaded message
      CompleteOrderHandler.cs — [AggregateHandler]
      CancelOrderHandler.cs   — [AggregateHandler]
      OrderCommandEndpoints.cs — HTTP POST endpoints for state transitions
      FulfillmentNotificationHandler.cs — handles cascaded message
    Projections/
      OrderSummaryProjection.cs   — inline read model
      OrderTimelineProjection.cs  — async audit trail
    ReadModels/
      OrderSummary.cs
      OrderTimeline.cs
    Endpoints/
      OrderQueryEndpoints.cs  — GET endpoints (read side)
    Program.cs
tests/
  OrderManagement.Tests/
    Domain/
      OrderAggregateTests.cs  — pure unit tests, no database
```

## Related Articles

- [Event Sourcing in Practice: Marten and Wolverine Working Together](https://bradjolicoeur.com/article/marten-event-sourcing-wolverine)
- [Architecting for Concurrency: Wolverine's Approach to Shared Resources](https://bradjolicoeur.com/article/wolverine-concurrency-over-locks)
- [Scaling Wolverine](https://bradjolicoeur.com/article/scaling-wolverine-messaging-framework-concurrency-observability)
- [Do You Still Need Wolverine When AI Can Write the Code?](https://bradjolicoeur.com/article/wolverine-vs-ai-agents-messaging-framework)
