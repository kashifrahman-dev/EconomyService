# Economy Service

## Overview

Economy Service is a backend wallet/economy REST API developed as part of a Backend Developer technical assessment.

The service provides a simple game economy where authenticated players can:

* Earn virtual currency
* Purchase items using wallet balance
* Claim one-time rewards
* View wallet information
* View transaction history

The application is built using ASP.NET Core 8, Entity Framework Core, PostgreSQL, JWT authentication, Docker and Swagger/OpenAPI.

---

## Features

* User registration and login
* JWT-based authentication and authorization
* Player wallet management
* Credit virtual currency
* Purchase items with balance validation
* One-time reward claiming
* Transaction history and audit trail
* Current-user wallet ownership validation
* Request validation using Data Annotations
* Global exception handling middleware
* PostgreSQL persistent storage
* Entity Framework Core migrations
* Docker and Docker Compose support
* Integration tests using xUnit

---

## Architecture

The application follows a layered architecture:

```text
Client
  |
  v
Controllers
  |
  v
Services
  |
  v
Entity Framework Core
  |
  v
PostgreSQL
```

Authentication is handled using JWT Bearer tokens.

A global exception handling middleware is used to provide consistent error responses for unexpected application errors.

---

## Tech Stack

* **Framework:** ASP.NET Core 8 Web API
* **Language:** C#
* **ORM:** Entity Framework Core
* **Database:** PostgreSQL 16
* **Authentication:** JWT Bearer Authentication
* **API Documentation:** Swagger / OpenAPI
* **Testing:** xUnit + ASP.NET Core Integration Testing
* **Containerization:** Docker / Docker Compose
* **Database Provider:** Npgsql

---

## Authentication

The API uses JWT Bearer authentication.

### Register

```http
POST /api/Auth/register
```

Example request:

```json
{
  "fullName": "Test User",
  "email": "testuser@example.com",
  "password": "Test@12345"
}
```

### Login

```http
POST /api/Auth/login
```

Example request:

```json
{
  "email": "testuser@example.com",
  "password": "Test@12345"
}
```

A successful login returns a JWT token.

The token can then be supplied in Swagger using:

```text
Authorization: Bearer <your-token>
```

---

## Wallet APIs

All wallet APIs require JWT authentication.

| Method | Endpoint                              | Description             |
| ------ | ------------------------------------- | ----------------------- |
| POST   | `/v1/wallets/{playerId}/credit`       | Credit virtual currency |
| GET    | `/v1/wallets/{playerId}`              | Get wallet details      |
| POST   | `/v1/wallets/{playerId}/purchase`     | Purchase an item        |
| POST   | `/v1/wallets/{playerId}/claim-reward` | Claim a one-time reward |
| GET    | `/v1/wallets/{playerId}/transactions` | Get transaction history |

The authenticated user can access only their own wallet.

---

## Docker Setup

The project includes Docker Compose configuration for running the API and PostgreSQL together.

From the repository root:

```bash
cd EconomyService
docker compose up -d --build
```

This starts:

* PostgreSQL 16
* Economy Service API

PostgreSQL is exposed on host port `5433` to avoid conflicts with other PostgreSQL installations.

The API is exposed on:

```text
http://localhost:8080
```

### Check running containers

```bash
docker compose ps
```

### View API logs

```bash
docker compose logs -f economyservice
```

### Stop the application

```bash
docker compose down
```

The PostgreSQL data is stored in a Docker volume so that data is preserved when the containers are stopped.

---

## Swagger

When running through Docker, Swagger is available at:

```text
http://localhost:8080/swagger
```

Swagger can be used to:

* Register a user
* Login and obtain a JWT token
* Authorize the API using the Bearer token
* Test wallet APIs
* View request and response models

---

## Local Development

To run the API without Docker:

### 1. Restore dependencies

```bash
dotnet restore
```

### 2. Apply Entity Framework migrations

```bash
dotnet ef database update --project ./EconomyService/EconomyService.csproj
```

Make sure the `DefaultConnection` configuration points to the intended PostgreSQL database.

### 3. Run the API

```bash
dotnet run --project ./EconomyService/EconomyService.csproj
```

Use the application URL displayed in the terminal to open Swagger.

---

## Database

Entity Framework Core migrations are used to manage database schema changes.

The database contains entities including:

* Users
* Wallets
* Transactions

Wallet inventory and claimed rewards are persisted using JSON-based storage in PostgreSQL.

The wallet is associated with a user through a foreign-key relationship.

---

## Testing

The project includes integration tests covering authentication and protected API behavior.

Run all tests from the repository root:

```bash
dotnet test ./EconomyService.Tests/EconomyService.Tests.csproj
```

Current integration test status:

```text
Total: 12
Passed: 12
Failed: 0
```

---

## Build

To create a Release build:

```bash
dotnet build ./EconomyService/EconomyService.csproj -c Release
```

---

## Resilience

### External Inventory Service

If the inventory system becomes a separate service, the Outbox Pattern can be introduced together with asynchronous message processing.

The wallet transaction would first be committed successfully in the wallet database. An outbox event could then be processed to notify the inventory service.

This helps prevent inconsistent states caused by partial failures.

### Duplicate Requests

For operations where duplicate execution must be prevented, clients can provide a unique idempotency key.

The service can store processed request keys and return the previously stored response when the same request is received again.

### Crash Recovery

Wallet data is persisted in PostgreSQL.

Committed database transactions remain durable after an application crash, while incomplete transactions are rolled back by the database.

### Audit Trail

All currency operations are recorded in the `Transactions` table.

This provides traceability for wallet balance changes and helps investigate unexpected transactions.

---

## Future Improvements

Possible future improvements include:

* Outbox Pattern
* Idempotency Key Store
* Background Worker for retry processing
* Message Queue such as RabbitMQ or Kafka
* Distributed Saga Pattern
* Centralized logging and monitoring
* Health checks
* Automated database migration during deployment
* CI/CD pipeline

---

## Project Structure

```text
EconomyService/
│
├── Authentication/
├── Controllers/
├── Data/
├── DTOs/
├── Interfaces/
├── Middleware/
├── Migrations/
├── Models/
├── Services/
│
├── Dockerfile
├── docker-compose.yml
├── Program.cs
└── EconomyService.csproj
│
EconomyService.Tests/
│
└── Integration/
```

---

## API Error Handling

The API uses consistent response structures for successful and failed operations.

Example:

```json
{
  "success": false,
  "statusCode": 404,
  "message": "Wallet not found."
}
```

Unexpected server-side exceptions are handled by the global exception handling middleware.

---

## Author

**Md Kashif Rahman**
