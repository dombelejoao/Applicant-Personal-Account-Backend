
# Admissions Suite (Monorepo)

Three APIs + a worker:
- **Identity.Api** â€” JWT auth (access + refresh), roles (Applicant, Manager, HeadManager, Admin), manager CRUD.
- **Admissions.Api** â€” applicant profiles, documents & scans, admissions, selected programs, staff views, status changes, notification queue.
- **Catalog.Api** â€” reference data, Quartz job for daily sync from external service.
- **Notifications.Worker** (optional) â€” polls DB or reads MQ and sends email.

**Stack**: .NET 8, EF Core, PostgreSQL, Quartz, NLog, Swagger, HealthChecks.

## Getting Started
```bash
# 1) generate solution & add projects
./scripts/setup-sln.sh      # or: pwsh ./scripts/setup-sln.ps1

# 2) start infra & run migrations later
docker compose -f docker/docker-compose.yml up -d

# 3) run projects
cd src/Identity.Api && dotnet run
cd src/Catalog.Api && dotnet run
cd src/Admissions.Api && dotnet run
```

## Configuration
Copy `docker/env.sample` to `.env` or set variables in your shell. Each API has `appsettings.json` with placeholders for DB, JWT, SMTP.

## Health Checks
- `/health` (overall)
- `/health/ready` (dependencies)
- `/health/live` (liveness)

## Migrations (example)
```bash
cd src/Admissions.Api
dotnet ef migrations add Initial --startup-project . --context AdmissionsDbContext
dotnet ef database update --startup-project . --context AdmissionsDbContext
```


# â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
# Scripts
# â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

