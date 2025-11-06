# Trust & Safety Backend (CQRS + Event Sourcing, .NET 8, PostgreSQL)

Production-grade repo for posts/comments with image uploads, moderation adapters, rate limits, OpenTelemetry, Prometheus, Grafana, k6 tests.

## Quick Start

```bash
# 1) Tools
dotnet --version
docker compose version

# 2) Infra (local)
docker compose -f deploy/docker/compose.yaml up -d

# 3) Restore & run
dotnet restore
dotnet build -c Debug
dotnet run --project src/Api/Api.csproj


1) `docker compose up -d db otel prometheus grafana jaeger`
2) `dotnet tool install --global dotnet-ef`
3) `dotnet ef migrations add Init --project src/Infrastructure/Infrastructure.csproj --startup-project src/Api/Api.csproj`
4) `dotnet ef database update --project src/Infrastructure/Infrastructure.csproj --startup-project src/Api/Api.csproj`
`docker run -d --name ts-postgres \
  -p 5432:5432 \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=trustsafety \
  -v ts-pgdata:/var/lib/postgresql/data \
  postgres:16`
5) `dotnet run --project src/Api/Api.csproj`
6) `k6 run k6/smoke.js`

Prometheus: http://localhost:9090  Grafana: http://localhost:3000  Jaeger: http://localhost:16686


## Load Test (k6)

```bash
BASE_URL=http://localhost:5000 k6 run k6/smoke.js
BASE_URL=http://localhost:5000 k6 run k6/ramping.js
BASE_URL=http://localhost:5000 k6 run k6/slow-internet-profile.js