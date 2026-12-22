# EShopMicro

A small e-commerce system built as .NET 8 microservices, with a React 19 + TypeScript UI. It covers the main patterns used in production: API gateway, JWT auth with roles, async messaging, resilience, health checks, structured logging, Docker and cloud deployment.

## Architecture

```
React UI --> YARP Gateway (JWT validation, CORS, role policies)
                 |--> Identity.API  (register/login, issues JWT)  --> IdentityDb
                 |--> Catalog.API   (products, stock)             --> CatalogDb
                 |--> Orders.API    (orders)                      --> OrdersDb
Orders.API --HTTP (Polly)--> Catalog.API
Orders.API --OrderCreated event--> RabbitMQ --> Catalog.API (reduces stock)
```

## Tech stack
- .NET 8, ASP.NET Core Web API, EF Core, SQL Server
- YARP reverse proxy, JWT bearer auth, BCrypt password hashing
- RabbitMQ with MassTransit
- Polly (retry, circuit breaker, timeout) via Microsoft.Extensions.Http.Resilience
- Serilog with correlation ids, liveness and readiness health checks
- Docker, Docker Compose, Azure Container Apps, Azure SQL, Azure Container Registry
- React 19, TypeScript, Vite, axios, react-router

## Run locally
```bash
docker compose up --build
cd frontend
npm install
npm run dev
```
- UI: http://localhost:5173
- Gateway: http://localhost:5000
- RabbitMQ UI: http://localhost:15672 (guest / guest)

## Key design decisions
- **Layered services** (controller, service, repository) with DTOs, so the API contract is separate from the entities.
- **Database per service**, with no cross-service joins. Orders stores a snapshot of product name and price.
- **JWT validated once at the gateway**, with role policies per route (401 vs 403). Only the gateway is public in the cloud deployment.
- **Idempotent consumer**: Catalog records processed message ids in the same transaction as the stock update, so redelivery cannot reduce stock twice.
- **Resilience**: retry with backoff and jitter, circuit breaker, per-attempt and total timeouts, and a clean 503 with Retry-After.
- **Observability**: a correlation id flows through the gateway, services and the RabbitMQ message. `/health/live` has no dependency checks; `/health/ready` checks SQL and RabbitMQ.

## Known limitations
- No outbox pattern: an order could be saved without its event if the app crashes between the two steps.
- Orders stay `Pending`, since there is no saga confirming stock reservation.
- Dev secrets in compose are for local use only; real deployments should use Key Vault.

## Azure deployment
Deployed once to Azure Container Apps (public gateway, internal services, RabbitMQ as a container app, Azure SQL serverless), verified end to end, then torn down to avoid cost. Screenshots are in `docs/`.
