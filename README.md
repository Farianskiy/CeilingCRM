# CeilingCRM

CeilingCRM is organized as a .NET Clean Architecture backend with a reserved frontend workspace.

## Structure

- `backend/src/CeilingCRM.Domain` — enterprise rules; has no project dependencies.
- `backend/src/CeilingCRM.Application` — application contracts and use cases; depends on Domain.
- `backend/src/CeilingCRM.Engine` — application workflow implementations; depends on Application.
- `backend/src/CeilingCRM.Infrastructure` — shared external-service implementations; depends on Application.
- `backend/src/CeilingCRM.Infrastructure.Postgres` — PostgreSQL-specific implementation; depends on Infrastructure and Application.
- `backend/src/CeilingCRM.Web` — ASP.NET Core entry point and composition root.
- `frontend` — reserved for the client application.

## Local build

```powershell
dotnet restore CeilingCRM.sln
dotnet build CeilingCRM.sln --no-restore
```

## Containers

Create a local `.env` from `.env.example` if different credentials are needed, then use Docker Compose. The API is exposed on port `8080`, and PostgreSQL on port `5432` by default.

