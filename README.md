# Real-Time Order Notification System

An event-driven e-commerce order notification system built with **.NET 9**, **Clean Architecture**, **MassTransit**, **RabbitMQ**, **SignalR**, and the **Transactional Outbox Pattern**.

---

## Architecture Overview

```
????????????????     ????????????????????     ????????????????????????
?   API Layer  ??????? Application Layer??????? Infrastructure Layer ?
?  Controllers ?     ? Commands/Queries ?     ? EF Core, MassTransit ?
?  Middleware  ?     ? Event Handlers   ?     ? SignalR, Email, Repos ?
????????????????     ? Validators       ?     ????????????????????????
                     ? DTOs/Contracts   ?               ?
                     ????????????????????               ?
                              ?                         ?
                     ????????????????????     ????????????????????????
                     ?   Domain Layer   ?     ?   SQL Server (DB)    ?
                     ? Entities, Enums  ?     ? Users, Orders,       ?
                     ? Domain Events    ?     ? OutboxMessages       ?
                     ????????????????????     ????????????????????????
```

### Clean Architecture Layers

| Layer | Responsibility |
|---|---|
| **Domain** | Entities (`Order`, `User`), enums (`OrderStatus`), domain events, base types |
| **Application** | CQRS commands/queries via MediatR, FluentValidation, domain event handlers, contracts, DTOs |
| **Infrastructure** | EF Core persistence, MassTransit + RabbitMQ messaging, SignalR notifications, email services |
| **API** | ASP.NET Core controllers, global exception middleware, SignalR hub endpoint |

---

## Event-Driven Data Flow

**Step-by-step when an order status changes:**

```
1. Client calls PUT /api/orders/{id}/status
2. OrdersController sends UpdateOrderStatusCommand via MediatR
3. UpdateOrderStatusCommandHandler:
   a. Loads the Order from the database
   b. Calls order.UpdateStatus(newStatus) — domain logic validates the transition
   c. The Order entity raises an OrderStatusChangedDomainEvent
   d. Calls IUnitOfWork.SaveChangesAsync()
4. UnitOfWork.SaveChangesAsync():
   a. Extracts domain events from tracked entities
   b. Dispatches each event via MediatR.Publish()
   c. OrderStatusChangedDomainEventHandler publishes an OrderStatusChangedMessage
      to MassTransit's IPublishEndpoint
   d. MassTransit's EF Outbox intercepts the publish and writes the message
      to the OutboxMessages table (NOT directly to RabbitMQ)
   e. DbContext.SaveChangesAsync() commits the order update AND the outbox
      message in a SINGLE database transaction
5. MassTransit's background delivery service reads OutboxMessages and publishes
   them to RabbitMQ
6. OrderStatusChangedConsumer receives the message from RabbitMQ:
   a. Sends real-time in-app notification via SignalR
   b. Sends email notification via the email service
```

---

## Why the Outbox Pattern?

Without the outbox pattern, updating the database and publishing a message to RabbitMQ are **two separate operations** (a "dual-write"):

| Scenario | Problem |
|---|---|
| DB succeeds, RabbitMQ fails | Order updated but notification never sent |
| RabbitMQ succeeds, DB fails | Notification sent for a change that never happened |

### How the Outbox Pattern Solves This

1. The outbox message is written to the **same database** in the **same transaction** as the order update
2. If the transaction commits, both the order change and the message are persisted atomically
3. A background worker reads from `OutboxMessages` and publishes to RabbitMQ
4. This guarantees **at-least-once delivery** — if the DB commit succeeds, the message **will** eventually be published

MassTransit's `AddEntityFrameworkOutbox` handles all of this automatically.

---

## Database Schema (Minimal)

| Table | Purpose |
|---|---|
| `Users` | Customer information (Name, Email) |
| `Orders` | Order data (UserId, ProductName, Amount, Status) |
| `OutboxMessage` | MassTransit outbox — messages pending delivery to RabbitMQ |
| `OutboxState` | MassTransit outbox delivery tracking |
| `InboxState` | MassTransit inbox for idempotent message consumption |

---

## Real-Time Notifications

### In-App (SignalR)
- Clients connect to `/hubs/order-notifications`
- Clients join a group by calling `JoinUserGroup(userId)`
- When an order status changes, `SignalRNotificationService` pushes a `ReceiveOrderNotification` event to the user's group

### Email (SendGrid)
- `MockEmailService` logs emails during development
- `SendGridEmailService` sends real emails in production via the SendGrid API
- Swap implementations in `DependencyInjection.cs`

---

## Scalability Approach

### Horizontal Scaling of Consumers
- Deploy multiple instances of the notification consumer
- MassTransit + RabbitMQ automatically distribute messages across competing consumers
- Configure `PrefetchCount` and `ConcurrentMessageLimit` on the endpoint for high throughput

### Message Queue Buffering
- RabbitMQ acts as a buffer during peak traffic (e.g., flash sales)
- Producers can publish at full speed; consumers process at their own rate
- No messages are lost — they queue until a consumer is available

### Independent Scaling
- **Order Service** (API + publisher) scales based on HTTP request load
- **Notification Service** (consumers) scales based on message queue depth
- Both services can be deployed and scaled independently

---

## Testing Strategy

| Type | Tool | Coverage |
|---|---|---|
| **Domain unit tests** | xUnit | Order creation, status transitions, domain events, invalid transitions |
| **Application unit tests** | xUnit + Moq | Command handlers (CreateOrder, UpdateOrderStatus), validators |
| **Integration tests** | xUnit + MassTransit in-memory harness | Publish OrderStatusChangedMessage ? consumer triggered ? SignalR + email called |

### Run Tests

```bash
dotnet test --verbosity normal
```

---

## Monitoring (Deferred)

Full monitoring is **not yet implemented**, but the recommended approach is:

- **Prometheus + Grafana** for metrics (API latency, consumer throughput, queue depth)
- **Queue failure tracking** via MassTransit's error/dead-letter queues
- **Notification delivery tracking** — log and monitor email delivery rates and SignalR connection counts
- **Health checks** — ASP.NET Core health check endpoints for the API, database, and RabbitMQ

---

## CI/CD & Version Control

### Git Strategy
- Use **feature branches** (`feature/add-order-notifications`)
- Pull requests with code review
- Protect `main` branch

### CI Pipeline
```
1. Restore dependencies
2. Build solution
3. Run tests (unit + integration)
4. Publish artifacts
```

### CD Pipeline
```
1. Deploy Order Service (API) independently
2. Deploy Notification Service (consumers) independently
3. Run smoke tests against deployed endpoints
```

### Safe Rollout Strategy
- **Blue/green deployments** or **rolling updates** in Kubernetes/App Service
- **Canary releases** — route a small percentage of traffic to the new version
- **Feature flags** — toggle new notification channels without redeployment
- **Rollback** — revert to previous container/deployment slot if smoke tests fail

---

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RealTimeOrderNotificationDb;..."
  },
  "RabbitMQ": {
    "Host": "localhost",
    "Username": "guest",
    "Password": "guest"
  },
  "SendGrid": {
    "ApiKey": "YOUR_SENDGRID_API_KEY",
    "FromEmail": "noreply@yourdomain.com"
  }
}
```

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/users` | Create a user |
| `GET` | `/api/users/{id}` | Get a user |
| `POST` | `/api/orders` | Create an order (status = Placed) |
| `GET` | `/api/orders` | Get all orders |
| `GET` | `/api/orders/{id}` | Get an order by ID |
| `PUT` | `/api/orders/{id}/status` | Update order status |

---

## Project Structure

```
??? API/
?   ??? Controllers/         # OrdersController, UsersController
?   ??? Middleware/           # GlobalExceptionHandlerMiddleware
??? Application/
?   ??? Behaviors/            # ValidationBehavior (MediatR pipeline)
?   ??? Contracts/            # OrderStatusChangedMessage (MassTransit contract)
?   ??? DTOs/                 # Request/Response records
?   ??? Features/Orders/
?   ?   ??? Commands/         # CreateOrder, UpdateOrderStatus
?   ?   ??? EventHandlers/    # OrderStatusChangedDomainEventHandler
?   ?   ??? Queries/          # GetAllOrders, GetOrderById
?   ?   ??? Validators/       # CreateOrderCommandValidator
?   ??? Interfaces/           # IOrderRepository, IEmailService, etc.
??? Domain/
?   ??? Common/               # BaseEntity, IDomainEvent
?   ??? Entities/             # Order, User
?   ??? Enums/                # OrderStatus
?   ??? Events/               # OrderStatusChangedDomainEvent
??? Infrastructure/
?   ??? Email/                # MockEmailService, SendGridEmailService
?   ??? Messaging/Consumers/  # OrderStatusChangedConsumer
?   ??? Notifications/        # OrderNotificationHub, SignalRNotificationService
?   ??? Persistence/          # ApplicationDbContext, UnitOfWork, Repositories
??? Tests/
?   ??? Domain/               # OrderTests
?   ??? Application/          # Handler + Validator tests
?   ??? Integration/          # MassTransit consumer integration tests
??? Program.cs
??? appsettings.json
??? README.md
```
