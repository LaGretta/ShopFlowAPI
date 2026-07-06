# ShopFlowAPI

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-ready-2496ED?logo=docker&logoColor=white)
![Tests](https://img.shields.io/badge/tests-13%20passing-brightgreen)

A clean, production-style **e-commerce backend API** built with ASP.NET Core 10 and Onion Architecture. It covers the core commerce flow — user authentication with roles, a product catalog with pagination and filtering, a per-user cart, and a transactional checkout that atomically creates an order and decrements stock.

---

## Tech Stack

| Concern            | Technology                                  |
| ------------------ | ------------------------------------------- |
| Framework          | ASP.NET Core 10 (Web API)                   |
| Persistence        | Entity Framework Core 10, SQL Server 2022   |
| Authentication     | JWT Bearer tokens + role-based authorization|
| Mapping            | AutoMapper                                  |
| Validation         | FluentValidation                            |
| Testing            | xUnit + Moq (13 unit tests)                 |
| Containerization   | Docker + Docker Compose                     |

---

## Architecture

The solution follows **Onion Architecture**, keeping the domain at the center and pointing all dependencies inward. Outer layers depend on inner layers — never the reverse — so business rules stay independent of the database and web framework.

```
┌─────────────────────────────────────────────┐
│                    Api                        │  Controllers, JWT setup, DI wiring
│   ┌───────────────────────────────────────┐  │
│   │            Infrastructure              │  │  EF Core, repositories, Unit of Work,
│   │   ┌───────────────────────────────┐   │  │  password hasher, token generator
│   │   │          Application           │   │  │  Services, DTOs, interfaces,
│   │   │   ┌───────────────────────┐   │   │  │  validators, mapping profiles
│   │   │   │        Domain          │   │   │  │  Entities, enums — no dependencies
│   │   │   └───────────────────────┘   │   │  │
│   │   └───────────────────────────────┘   │  │
│   └───────────────────────────────────────┘  │
└─────────────────────────────────────────────┘

Dependency direction:  Api → Infrastructure → Application → Domain
```

- **ShopFlow.Domain** — entities (`User`, `Product`, `Category`, `CartItem`, `Order`, `OrderItem`, `Payment`) and enums. Zero external dependencies.
- **ShopFlow.Application** — use-case services, DTOs, repository/service interfaces, FluentValidation validators, and AutoMapper profiles. Defines the contracts the outer layers implement.
- **ShopFlow.Infrastructure** — EF Core `AppDbContext`, repository implementations, Unit of Work, JWT token generator, and password hasher.
- **ShopFlowAPI** — thin controllers, authentication/authorization pipeline, and dependency injection composition root.

---

## Key Features

- **JWT authentication with roles** — register/login issue a signed JWT carrying the user id, email, and role (`Customer` / `Admin`). Admin-only endpoints are guarded with `[Authorize(Roles = "Admin")]`.
- **Product catalog** — paginated listing with optional category filter and free-text search, returned as a `PagedResultDto<T>` with total count and page metadata.
- **Cart** — per-user cart scoped to the authenticated identity; adding an existing product merges quantities.
- **Transactional checkout** — validates stock, then within a single database transaction creates the order and its items, records a payment, decrements product stock, and clears the cart. Any failure rolls the whole operation back.
- **Unit of Work** — a single `SaveChanges`/transaction boundary shared across repositories for consistency.
- **13 unit tests** — service-layer coverage with xUnit and Moq.

---

## Endpoints

Base path: `/api`

| Method | Route                        | Auth       | Description                              |
| ------ | ---------------------------- | ---------- | ---------------------------------------- |
| POST   | `/auth/register`             | Public     | Register a new user, returns a JWT       |
| POST   | `/auth/login`                | Public     | Log in, returns a JWT                    |
| GET    | `/products`                  | Public     | Paged catalog (`pageNumber`, `pageSize`, `categoryId`, `search`) |
| GET    | `/products/{id}`             | Public     | Get a single product                     |
| POST   | `/products`                  | Admin      | Create a product                         |
| PUT    | `/products/{id}`             | Admin      | Update a product                         |
| DELETE | `/products/{id}`             | Admin      | Delete a product                         |
| GET    | `/category`                  | Public     | List categories                          |
| POST   | `/category`                  | Admin      | Create a category                        |
| GET    | `/cart`                      | User       | Get the current user's cart              |
| POST   | `/cart/items`                | User       | Add an item to the cart                  |
| PUT    | `/cart/items/{id}`           | User       | Update a cart item's quantity            |
| DELETE | `/cart/items/{id}`           | User       | Remove a cart item                       |
| POST   | `/orders/checkout`           | User       | Check out the cart into an order         |
| GET    | `/orders/my`                 | User       | List the current user's orders           |
| GET    | `/orders/{id}`               | User       | Get one of the user's orders             |
| PATCH  | `/orders/{orderId}/status`   | Admin      | Update an order's status                 |
| PATCH  | `/orders/{orderId}/cancel`   | User       | Cancel an order and restock its items    |

> Send the JWT on protected routes via the `Authorization: Bearer <token>` header.

---

## How to Run

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local instance for the `dotnet run` path) **or** Docker (for the Compose path)

### Run locally

1. Set the connection string in `ShopFlowAPI/appsettings.json` to your SQL Server instance.
2. From the solution root:

   ```bash
   dotnet run --project ShopFlowAPI --launch-profile http
   ```

   The app applies EF Core migrations on startup and listens on `http://localhost:5103`.
   Swagger UI is available at `http://localhost:5103/swagger` in the Development environment.

### Run with Docker

From the `ShopFlowAPI` directory (which contains `docker-compose.yml`):

```bash
docker compose up --build
```

This starts two containers:
- **shopflow-api** — the API on `http://localhost:8080`
- **shopflow-mssql** — SQL Server 2022 with a persistent volume

Migrations are applied automatically once the database is reachable.

### Run the tests

```bash
dotnet test
```

---

## Configuration

Key settings live in `appsettings.json` (overridable via environment variables using the `__` separator, e.g. `Jwt__Key`):

| Key                                | Purpose                          |
| ---------------------------------- | -------------------------------- |
| `ConnectionStrings:DefaultConnection` | SQL Server connection string  |
| `Jwt:Key`                          | Symmetric signing key            |
| `Jwt:Issuer` / `Jwt:Audience`      | Token issuer and audience        |
