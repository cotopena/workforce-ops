# Workforce Ops

Portfolio project for a workforce-operations console that handles coverage
incidents, shift swaps, approvals, audit history, and service visibility.

## Tech Stack

- Frontend: Angular, TypeScript, standalone components, template-driven forms
- API: ASP.NET Core 10, C#, controllers, OpenAPI
- Relational data: PostgreSQL via EF Core + Npgsql
- Audit trail: MongoDB via `MongoDB.Driver`
- Messaging: RabbitMQ via `RabbitMQ.Client`
- Worker: .NET background worker for queue consumption
- Monitoring: Prometheus metrics endpoint and Grafana datasource provisioning

## Highlights

- Angular manager UI for coverage incidents, shift-swap requests, approval queue,
  and audit timeline
- ASP.NET Core API with incident, shift-swap, dashboard, and audit endpoints
- PostgreSQL-ready persistence for incidents and shift swaps
- MongoDB-ready audit trail storage
- RabbitMQ event publication on shift-swap create/approve actions
- Worker service that consumes queued events and appends audit records
- `/health` and `/metrics` endpoints for service visibility

## Repository Layout

- `workforce-ops-web/`
  Angular UI for managers and operations leads
- `workforce-ops-api/`
  ASP.NET Core Web API and seeded domain data
- `workforce-ops-worker/`
  .NET worker that polls RabbitMQ and writes worker-side audit events
- `compose.yaml`
  Local infra for PostgreSQL, MongoDB, RabbitMQ, Prometheus, and Grafana

## Run Order

### Quick Demo Mode

This is the safest local path. It keeps the API on in-memory data and leaves
MongoDB and RabbitMQ disabled by default.

1. Start the API:

```bash
cd workforce-ops-api
PATH="../.dotnet:$PATH" dotnet run --urls http://localhost:8080
```

2. Start the Angular UI:

```bash
cd workforce-ops-web
npm start
```

Then open:

- UI: `http://localhost:4200`
- API OpenAPI JSON route: `http://localhost:8080/openapi/v1.json`
- Health: `http://localhost:8080/health`
- Metrics: `http://localhost:8080/metrics`

### Full Local Infra Mode

1. Start Docker Desktop.
2. From this folder, run:

```bash
cp .env.example .env
docker compose up -d
```

3. Start the API with infrastructure enabled:

```bash
cd workforce-ops-api
Mongo__Enabled=true RabbitMq__Enabled=true PATH="../.dotnet:$PATH" \
  dotnet run --urls http://localhost:8080
```

4. Start the worker with infrastructure enabled:

```bash
cd workforce-ops-worker
Mongo__Enabled=true RabbitMq__Enabled=true PATH="../.dotnet:$PATH" dotnet run
```

5. Start the Angular UI:

```bash
cd workforce-ops-web
npm start
```

Then open:

- UI: `http://localhost:4200`
- API OpenAPI JSON route: `http://localhost:8080/openapi/v1.json`
- Health: `http://localhost:8080/health`
- Metrics: `http://localhost:8080/metrics`
- RabbitMQ management: `http://localhost:15672`
- Prometheus: `http://localhost:9090`
- Grafana: `http://localhost:3000`

## Notes

- The API defaults to `InMemory` storage so the app can boot without Docker.
- MongoDB and RabbitMQ are disabled by default in local config. Enable them with
  `Mongo__Enabled=true` and `RabbitMq__Enabled=true` when you want the full
  infrastructure path.
- To force PostgreSQL for the API, set `DatabaseProvider=Postgres` in
  `workforce-ops-api/appsettings.Development.json` or via environment variable.
- The Angular app falls back to mock data when the API is offline, so the UI is
  always demoable.

## Why This Exists

This project was built as a portfolio piece to demonstrate:

- Angular frontend delivery
- ASP.NET Core / C# backend work
- SQL plus document-store thinking
- queue-driven workflows
- service health and telemetry
- production-style architecture, even in a small portfolio slice

## License

MIT
