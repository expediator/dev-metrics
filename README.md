# DevMetrics — Developer Productivity Dashboard

Track commits, PR cycle times, deploy frequency, and bug rates across your engineering team.

## Stack
| Layer | Tech |
|-------|------|
| API | ASP.NET Core 8 Minimal API |
| ORM | Entity Framework Core 8 + SQLite |
| Docs | Swagger / OpenAPI |
| Frontend | HTML + Chart.js + Tailwind CDN |

## Quick Start
```bash
cd DevMetrics.Api
dotnet run
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
# Frontend: open frontend/index.html in browser
```

## API Endpoints
| Method | Path | Description |
|--------|------|-------------|
| GET | /api/metrics/summary | 30-day aggregate: commits, PR time, deploy freq, bug rate |
| GET | /api/metrics/daily | Daily breakdown with optional ?from=&to= |
| POST | /api/events | Ingest GitHub webhook event |
| GET | /api/developers | All devs with their metrics |
| GET | /api/developers/{id}/breakdown | Per-developer detail + daily series |
