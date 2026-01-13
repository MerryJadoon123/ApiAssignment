
All incoming requests must pass through this pipeline.

---

## Architecture

### Database Entities

- **Customers**
  - Stores API keys and assigned tiers

- **TierPlans**
  - Defines rate limits and monthly quotas

- **ApiUsageLogs**
  - Stores each API request

- **MonthlyUsageSummaries**
  - Aggregated monthly usage for billing

---

### Middleware

- **ApiKeyAuthMiddleware**
  - Validates the `X-API-KEY` header
  - Loads customer and tier information

- **TierEnforcementMiddleware**
  - Applies per-second rate limiting
  - Enforces monthly usage quotas

- **UsageLoggingMiddleware**
  - Logs successful API requests

---

### Services

- **RateLimiter**
  - In-memory per-second request limiting

- **QuotaService**
  - Tracks monthly usage using the database

---

## Technology Stack

- .NET 8 (ASP.NET Core)
- Entity Framework Core
- SQL Server 2022
- Docker & Docker Compose
- Swagger (OpenAPI)

---

## Running the Application (Docker)

### Prerequisites

- Docker Desktop

### Run Command

From the project root directory:

```bash
docker compose up --build
