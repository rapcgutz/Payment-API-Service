# Payment API Service

Payments API built with **ASP.NET Core 9**, **Clean Architecture**, and **CQRS** using **MediatR**, **FluentValidation**, and **JWT Bearer authentication**.

---

## Project Structure

```
Payment/
├── Payment.API                   → Entry point, controllers, middleware
├── Payment.Application           → CQRS, commands, queries, validators
├── Payment.Domain                → Entities, enums (zero dependencies)
├── Payment.Infrastructure        → EF Core, repositories, JWT, BCrypt
├── Payment.Domain.Tests          → Entity and state transition tests
├── Payment.Application.Tests     → Handler, validation, idempotency tests
└── Payment.Infrastructure.Tests  → Repository, JWT, BCrypt tests
```

---

## Getting Started

### Prerequisites
- .NET 9 SDK
- SQL Server

### Setup

**1. Clone the repository**

```bash
git clone <repo-url>
cd Payment
```

**2. Initialize user secrets**

```bash
cd Payment.API
dotnet user-secrets init
dotnet user-secrets set "Jwt:Secret" "your-super-secure-secret-min-32-chars!"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=PaymentDb;Trusted_Connection=True;TrustServerCertificate=True"
```

**3. Run migrations**

```bash
dotnet ef database update --project Payment.Infrastructure --startup-project Payment.API
```

**4. Seed an API client**

Generate the BCrypt hash first by running the API and calling:
```
GET /api/auth/dev/hash?secret=yourpassword
```
Add this temporary endpoint to AuthController.cs 
```http
[HttpGet("hash")]
public IActionResult GetHash([FromQuery] string secret)
{
    var hash = BCrypt.Net.BCrypt.HashPassword(secret, workFactor: 12);
    return Ok(hash);
}
```


Then run this SQL:
```sql
INSERT INTO ApiClients (Id, ClientId, ClientSecretHash, Name, IsActive, CreatedAt)
VALUES (NEWID(), 'test-client', '<bcrypt-hash>', 'Test Client', 1, GETUTCDATE())
```

**5. Run the API**

```bash
dotnet run --project Payment.API
```

**6. Open Scalar UI**

```
https://localhost:7000/scalar/v1
```

---

## API Endpoints

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| `POST` | `/api/auth/token` | Authenticate and receive JWT | ❌ |
| `POST` | `/api/payments` | Process a payment | ✅ |
| `GET` | `/api/payments/{id}` | Get payment by ID | ✅ |
| `GET` | `/api/payments` | Get all payments | ✅ |

### Authenticate

```http
POST /api/auth/token
Content-Type: application/json

{
  "clientId": "test-client",
  "clientSecret": "yourpassword"
}
```

### Process a Payment

```http
POST /api/payments
Authorization: Bearer eyJhbG...
Content-Type: application/json

{
  "referenceId": "order-abc-001",
  "amount": 250.00,
  "currency": "USD"
}
```

### Success Response

```json
{
  "success": true,
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "referenceId": "order-abc-001",
    "amount": 250.00,
    "currency": "USD",
    "status": "Completed",
    "failureReason": null,
    "createdAt": "2025-01-01T00:00:00Z",
    "updatedAt": "2025-01-01T00:00:01Z"
  },
  "message": "Payment processed."
}
```

### Error Response

```json
{
  "success": false,
  "errorCode": "VALIDATION_ERROR",
  "message": "One or more validation errors occurred.",
  "errors": [
    "Amount must be greater than zero.",
    "Currency must be one of: USD, EUR, GBP, PHP, SGD, AUD."
  ]
}
```

### Supported Currencies

`USD` `EUR` `GBP` `PHP` `SGD` `AUD`

### HTTP Status Codes

| Status | ErrorCode | Scenario |
|---|---|---|
| `200` | — | Request succeeded |
| `401` | `UNAUTHORIZED` | Missing, invalid, or expired JWT |
| `403` | `FORBIDDEN` | Deactivated API client |
| `404` | `NOT_FOUND` | Payment ID not found |
| `422` | `VALIDATION_ERROR` | Input validation failed |
| `500` | `INTERNAL_ERROR` | Unhandled server error |

---

## Security

| Requirement | Implementation |
|---|---|
| Token-based authentication | JWT Bearer via `POST /api/auth/token` |
| Authorization checks | `[Authorize]` on all payment endpoints, `IsActive` check on client |
| No secrets in source code | `dotnet user-secrets` for local dev, environment variables for production |
| Expired tokens | `ValidateLifetime = true`, `ClockSkew = TimeSpan.Zero`, `Token-Expired` response header |
| Invalid credentials | BCrypt constant-time comparison, returns `401 UNAUTHORIZED` |
| Unauthorized access | Missing or malformed token returns `401` with structured error response |
| Replay / duplicate requests | Idempotency via `ReferenceId` — same request returns same result without reprocessing |

---

## Assumptions

1. **Single-tenant API** — designed for internal systems and trusted external integrations, not a public-facing multi-tenant platform.

2. **ClientId + ClientSecret authentication** — API clients authenticate with credentials rather than user accounts. This fits the integration use case described in the requirements.

3. **ReferenceId is caller-generated** — the client is responsible for generating a unique `ReferenceId` per payment intent. This is the standard idempotency key pattern used by payment processors like Stripe.

4. **Simulated payment processor** — `PaymentProcessor` simulates a real gateway with a randomized ~10% failure rate and a hard rejection above 500,000 in amount. In production this would be replaced with a real payment gateway SDK.

5. **SQL Server as the database** — chosen for its strong support of transactions and constraints which are critical for financial data integrity.

6. **Secrets managed outside source code** — `appsettings.json` contains no sensitive values. Secrets are managed via `dotnet user-secrets` locally and environment variables in production.

7. **Auto-migration on startup** — enabled for development convenience. In production, migrations should be run explicitly as part of the CI/CD pipeline.

---

## Architecture Decisions

### Clean Architecture

Strict dependency rule — outer layers depend on inner layers, never the reverse:

```
Payment.API → Payment.Application → Payment.Domain ← Payment.Infrastructure
```

| Layer | Responsibility |
|---|---|
| **Domain** | Zero external dependencies. Entities and Enums only. No knowledge of HTTP, databases, or any framework |
| **Application** | All use cases via CQRS. Defines interfaces that Infrastructure implements, keeping business logic decoupled from persistence |
| **Infrastructure** | Everything external — EF Core, JWT, BCrypt, payment processor. JWT auth registration lives here alongside `JwtService` |
| **API** | Delivery mechanism only. Thin controllers delegating all work to MediatR. Owns middleware and `Program.cs` |

### CQRS via MediatR

Commands (write) and Queries (read) are strictly separated. Each handler has a single responsibility making the codebase easy to navigate and test in isolation.

### MediatR Pipeline Behaviors

Two behaviors run automatically before every handler in order:

- `LoggingBehavior` — logs request name and elapsed time
- `ValidationBehavior` — runs FluentValidation and throws `ValidationApiException` if any rules fail

Controllers and handlers never perform manual validation or logging.

### Idempotency — Dual Layer

Duplicate payment prevention is enforced at two levels:

1. **Application layer** — checks for existing `ReferenceId` before processing, short-circuiting immediately for most duplicates
2. **Database layer** — unique index on `ReferenceId` as the true safety net for race conditions under concurrency

### Global Exception Middleware

`ExceptionHandlingMiddleware` catches all `ApiException` and `ValidationApiException` and maps them to a consistent `ApiResponse<T>` JSON structure. Controllers stay completely free of try/catch blocks.

### Validation Constants

All validation messages and error strings are centralized in `ValidationMessages.cs`. No hardcoded strings in validators, handlers, or middleware.

### Currency Enum as Source of Truth

The supported currency list in the validator is derived directly from the `Currency` enum:

```csharp
private static readonly HashSet<string> SupportedCurrencies =
    new(Enum.GetNames<Currency>(), StringComparer.OrdinalIgnoreCase);
```

Adding a new currency to the enum automatically updates the validator and error message — no manual syncing needed.

---

## Trade-offs

| Decision | Trade-off |
|---|---|
| **Custom JWT over Keycloak** | Demonstrates auth fundamentals clearly for this exam. In a real multi-service system, Keycloak or Auth0 would be the better choice |
| **SQL Server** | Requires a running instance for local dev but gives proper constraint enforcement and transactions critical for financial data |
| **Simulated processor** | Testable end-to-end without a real gateway but random failure rate makes processor-level tests non-deterministic |
| **Dual-layer idempotency** | Application check fast-circuits most duplicates but the DB unique constraint is still needed as the true guard under concurrency |
| **Auto-migrate on startup** | Convenient for development but unsuitable for production where migrations need controlled, reviewable deployments |
| **BCrypt work factor 12** | Strong brute-force resistance at ~300ms per hash — acceptable for an auth endpoint, not for high-frequency operations |
| **`ApiResponse<T>` wrapper** | Consistent response shape across all endpoints but adds nesting some consumers may find verbose |
| **No refresh tokens** | Simplifies the auth flow but clients must re-authenticate every 60 minutes when the token expires |
| **Currency enum as source of truth** | Validator and error messages auto-sync when new currencies are added — no manual list to maintain |

---

## Tests

### Test Projects

| Project | Covers |
|---|---|
| `Payment.Domain.Tests` | Entity creation, state transitions, all currency types |
| `Payment.Application.Tests` | Command/Query handlers, validation, idempotency, duplicate prevention |
| `Payment.Infrastructure.Tests` | Repository CRUD, JWT generation/validation/tamper detection, BCrypt hashing, payment processor |

### Running Tests

```bash
dotnet test
```

### Key Scenarios Covered

**Validate the request**
- Valid payment processes successfully
- Invalid currency throws `ApiException`
- Empty fields caught by `ValidationBehavior` pipeline

**Prevent duplicate charges**
- Same `ReferenceId` returns existing result without reprocessing
- `AddAsync` and processor never called on duplicate
- In-progress payment returns `Processing` status on duplicate

**Simulate payment processing**
- Processor success → `Completed` status, no failure reason
- Processor failure → `Failed` status with failure reason
- Amount exceeding limit → rejected with descriptive reason

**Infrastructure**
- Repository add, update, get by ID, get by reference, get all
- BCrypt hash uniqueness and verify correctness
- JWT generation, validation, expiry, and tamper detection

---

## Tech Stack

| | |
|---|---|
| Framework | ASP.NET Core 9 |
| Language | C# 13 |
| ORM | Entity Framework Core 9 |
| Database | SQL Server |
| CQRS | MediatR 12 |
| Validation | FluentValidation 11 |
| Authentication | JWT Bearer |
| Password Hashing | BCrypt.Net-Next (work factor 12) |
| API Documentation | Microsoft.AspNetCore.OpenApi + Scalar |
| Testing | xUnit, Moq, FluentAssertions |
