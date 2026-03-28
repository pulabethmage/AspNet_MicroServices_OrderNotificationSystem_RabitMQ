# 🐇 Order Notification System

![Image](https://github.com/user-attachments/assets/0654c34d-ba1f-477d-8754-c178e28a16f6)


### Learning Project: Microservices + RabbitMQ + MassTransit + ASP.NET 8

---

## 📐 Architecture Overview

```
┌─────────────────┐        ┌───────────────────┐        ┌─────────────────────┐
│   HTTP Client   │──POST─▶│   OrderService    │─────▶  │      RabbitMQ       │
│ (Swagger/curl)  │        │   (Web API)       │publish │  [order-placed queue]│
└─────────────────┘        └───────────────────┘        └──────────┬──────────┘
                                                                    │ consume
                                                         ┌──────────▼──────────┐
                                                         │  NotificationService│
                                                         │  (Worker Service)   │
                                                         └─────────────────────┘
```

**Flow:**
1. You POST an order to `OrderService`
2. `OrderService` publishes an `OrderPlaced` event to RabbitMQ
3. `NotificationService` is always listening — it picks up the message and processes it

---

## 📁 Project Structure

```
OrderNotificationSystem/
├── docker-compose.yml                    ← Runs everything together (optional)
│
├── Shared/                               ← Class Library (shared between services)
│   └── Contracts/
│       └── OrderPlaced.cs               ← The message contract
│
├── OrderService/                         ← ASP.NET Core Web API
│   ├── Controllers/
│   │   └── OrdersController.cs          ← API endpoints
│   ├── Properties/
│   │   └── launchSettings.json          ← Port configuration
│   ├── Program.cs                        ← App setup + MassTransit config
│   ├── OrderService.csproj
│   └── Dockerfile
│
└── NotificationService/                  ← Worker Service
    ├── OrderPlacedConsumer.cs            ← Handles incoming messages
    ├── Program.cs                        ← App setup + MassTransit config
    ├── NotificationService.csproj
    └── Dockerfile
```

---

## 🛠️ Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (for RabbitMQ)
- Visual Studio 2022 or VS Code

---

## 🚀 How to Run

### Step 1 — Start RabbitMQ (via Docker)

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

| Port  | Purpose                          |
|-------|----------------------------------|
| 5672  | AMQP — your app talks to RabbitMQ here |
| 15672 | RabbitMQ Management UI (browser) |

Verify it's running:
```bash
docker ps
```

### Step 2 — Run OrderService

Open **Terminal 1:**
```bash
cd OrderService
dotnet run
```

You'll see:
```
Now listening on: http://localhost:5096
```

### Step 3 — Run NotificationService

Open **Terminal 2:**
```bash
cd NotificationService
dotnet run
```

You'll see:
```
Application started. Press Ctrl+C to shut down.
```
It will sit quietly — waiting for messages from RabbitMQ.

---

## 🧪 Testing

### Via Swagger UI
Open → `http://localhost:5096/swagger`

Use `POST /api/orders` with this body:
```json
{
  "customerName": "John Doe",
  "customerEmail": "john@example.com",
  "totalAmount": 99.99
}
```

### Via curl
```bash
curl -X POST http://localhost:5096/api/orders \
  -H "Content-Type: application/json" \
  -d '{"customerName":"Jane","customerEmail":"jane@example.com","totalAmount":49.99}'
```

### Expected Result
After posting, switch to **Terminal 2** (NotificationService) and you'll see:
```
──────────────────────────────────────────
📧 New order received!
  Order ID   : xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
  Customer   : John Doe
  Email      : john@example.com
  Amount     : $99.99
──────────────────────────────────────────
✅ Notification sent to john@example.com
```

---

## 🐇 RabbitMQ Management UI

Open → `http://localhost:15672`
- **Username:** `guest`
- **Password:** `guest`

Things to explore:
- **Queues tab** — see your queue and message count
- **Exchanges tab** — see how MassTransit routes messages
- **Overview tab** — see message rates in real time

---

## 📦 How the Shared Project Works

Both services reference the `Shared` class library which contains the `OrderPlaced` message contract.

```
Shared/Contracts/OrderPlaced.cs
         │
         ├── referenced by OrderService     → publishes OrderPlaced
         └── referenced by NotificationService → consumes OrderPlaced
```

RabbitMQ carries the message as JSON bytes between the services.
MassTransit handles serialization/deserialization automatically:

```
OrderService          RabbitMQ              NotificationService
OrderPlaced  →→→  JSON bytes  →→→  OrderPlaced
{ OrderId.. }    {"OrderId"..}     { OrderId.. }
  (publish)         (queue)           (consume)
```

---

## 🔑 Key Concepts Learned

| Concept | Where it happens |
|---|---|
| **Publishing a message** | `OrdersController.cs` → `_publishEndpoint.Publish(orderPlaced)` |
| **Consuming a message** | `OrderPlacedConsumer.cs` → `Consume()` method |
| **Message contract** | `Shared/Contracts/OrderPlaced.cs` |
| **MassTransit setup** | `AddMassTransit(...)` in both `Program.cs` files |
| **Worker Service** | `NotificationService` uses `Microsoft.NET.Sdk.Worker` |
| **Queue auto-creation** | MassTransit creates the RabbitMQ queue automatically |

---

## 🧩 Experiments to Try

**1. Message Durability**
- Stop NotificationService
- POST several orders via Swagger
- Restart NotificationService
- Watch all queued messages get processed instantly ✅

**2. Watch Queue in Real Time**
- Stop NotificationService
- POST orders and watch the message count rise in RabbitMQ UI (`http://localhost:15672`)
- Start NotificationService and watch it drop to 0 ✅

**3. Load Balancing**
- Open two terminals and run NotificationService in both
- POST multiple orders
- Watch RabbitMQ split messages between both consumers automatically ✅

---

## ⚙️ NuGet Packages Used

| Package | Used In | Purpose |
|---|---|---|
| `MassTransit.RabbitMQ` | OrderService | Publish messages to RabbitMQ |
| `MassTransit.RabbitMQ` | NotificationService | Consume messages from RabbitMQ |
| `Swashbuckle.AspNetCore` | OrderService | Swagger UI |

Install them via:
```bash
dotnet add package MassTransit.RabbitMQ
dotnet add package Swashbuckle.AspNetCore
```

---

## 🐳 Docker Commands Reference

```bash
# Start RabbitMQ
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management

# Stop RabbitMQ
docker stop rabbitmq

# Start again (after stopping)
docker start rabbitmq

# View RabbitMQ logs
docker logs rabbitmq

# Remove container completely
docker rm -f rabbitmq
```

---

## ➡️ Next Steps

Once you're comfortable with this project, move on to:

**1. Add retry logic**
```csharp
cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
```

**2. Add a real email provider**
Integrate SendGrid or Mailgun inside `OrderPlacedConsumer.cs`

**3. Build the E-Commerce Flow**
Add an `InventoryService` that also listens to `OrderPlaced` — both
NotificationService and InventoryService receive the SAME message (Fanout exchange):
```
OrderPlaced
    ├──▶ NotificationService  (sends email)
    └──▶ InventoryService     (reduces stock)
```

**4. Add a database**
Save orders to SQL Server or PostgreSQL in OrderService before publishing to RabbitMQ.

---

## 💡 Why RabbitMQ? (The Big Picture)

| Problem without RabbitMQ | Solution with RabbitMQ |
|---|---|
| OrderService must wait for NotificationService | Async — OrderService publishes and moves on immediately |
| If NotificationService is down, order fails | Messages queue up and process when service restarts |
| Can't handle traffic spikes | Spin up more consumers — RabbitMQ load balances automatically |
| Services are tightly coupled | Services only know about the message, not each other |
