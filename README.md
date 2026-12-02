# Clean Architecture Microservice Template (.NET 10)

ASP.NET Core microservice template: Clean Architecture, DDD, CQRS with MediatR, EF Core + Dapper,
MassTransit/RabbitMQ with a transactional outbox. The sample domain is `Article` (create, publish, query).

## Use as a `dotnet new` template

```bash
dotnet new install ./AuthService          # path to this folder
dotnet new clean-service -n Acme.Orders   # replaces "AuthService" with your name
```

## Layout

```
src/
  Domain/          Aggregates, domain events, repository interfaces (no external dependencies)
  Application/     Commands/queries (MediatR), validators, DTOs, Result/Error, ports
  Infrastructure/  EF Core, Dapper, MassTransit (outbox + consumers), migrations
  API/             Controllers, ProblemDetails error handling, JWT auth, OpenAPI (Scalar)
  Shared.Contracts/ Integration events shared with other services
tests/
  AuthService.UnitTests/         Domain + application tests (no infrastructure)
  AuthService.IntegrationTests/  API tests on SQL Server + RabbitMQ via Testcontainers (needs Docker)
```

Dependencies point inwards: `API -> Application -> Domain`, `Infrastructure -> Application`.

## Key conventions

- **Errors**: expected failures are returned as `Result<T>` with a typed `Error` (`NotFound`, `Validation`, ...)
  and mapped to RFC 7807 responses by `ApiControllerBase.ToProblem`. `DomainException` maps to 400, validation to 400 with
  field errors, everything else to a generic 500.
- **Domain events** are dispatched inside `SaveChangesAsync` *before* the save. Handlers publish integration
  events, which are written to the MassTransit outbox in the same transaction as the aggregate change.
  Anything published outside a command (see `TestController`) needs a `SaveChangesAsync` to flush the outbox.
- **API contracts** return DTOs, never domain entities.

## Run locally

Secrets are not stored in `appsettings.json`. Development defaults live in `appsettings.Development.json`
(LocalDB, `guest/guest` RabbitMQ, a dev-only JWT key). Override with user-secrets or environment variables:

```bash
dotnet user-secrets set "Jwt:Key" "<random 32+ chars>" --project src/API
dotnet run --project src/API
```

In Development the API applies EF migrations on startup (`Database:MigrateOnStartup`). Open `/scalar/v1` for the API reference.

### With Docker

```bash
cp .env.example .env     # then edit the values
docker compose up --build
```

API on <http://localhost:8080> (`/scalar/v1`), RabbitMQ UI on <http://localhost:15672>.

## Migrations

```bash
dotnet ef migrations add <Name> -p src/Infrastructure -s src/API
dotnet ef database update      -p src/Infrastructure -s src/API
```

## Tests

```bash
dotnet test tests/AuthService.UnitTests
dotnet test tests/AuthService.IntegrationTests   # requires a running Docker daemon
```

## Notes

- MediatR is pinned to 12.5.0, the last MIT-licensed line. Check the license terms of MassTransit 9.x before production use.
- Package versions are centralised in `Directory.Packages.props`; warnings are errors (`Directory.Build.props`).
