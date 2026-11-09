# CLAUDE.md

Guidance for Claude (and any coding agent) working in this repository.

## What this project is

A web scraping / automation system built with .NET. A background **Worker** drives a headless browser with **Playwright** to collect data from a target website, normalizes it, and sends it over HTTP to an **API**. The API validates the data, applies business rules, and persists it to a relational database through the **Infrastructure** layer.

Start with a small, working end-to-end flow (MVP). Grow the architecture only when a concrete need appears.

## Solution layout

```text
AutomationDemo.sln
├── AutomationDemo.API/             ASP.NET Core Web API (minimal APIs, OpenAPI)
├── AutomationDemo.Worker/          .NET Worker Service (BackgroundService) + Playwright
├── AutomationDemo.Infrastructure/  EF Core persistence (DbContext, configurations, migrations)
└── compose.yaml                    Docker Compose
```

- Target framework: **.NET 9** (`net9.0`) for all projects. Nullable and implicit usings are enabled.
- Suggested folders as the code grows (a guide, not a requirement):
  - API: `Endpoints/` (or `Controllers/`), `Contracts/` (request/response DTOs), `Services/`
  - Worker: `ScrapingWorker.cs` (the `BackgroundService`), `Scraping/` (Playwright flows), `Scraping/Pages/` (page objects), `ApiClient/`, `Models/`
  - Infrastructure: `Persistence/AppDbContext.cs`, `Persistence/Configurations/`, `Persistence/Migrations/`, `DependencyInjection.cs`
  - Tests (when added): `tests/AutomationDemo.Api.Tests/`, `tests/AutomationDemo.Worker.Tests/` (xUnit)

## Architecture rules (must follow)

Dependency direction:

```text
AutomationDemo.API    ──project reference──▶  AutomationDemo.Infrastructure
AutomationDemo.Worker ──HTTP/REST only─────▶  AutomationDemo.API
```

1. The Worker **must not** reference `AutomationDemo.Infrastructure` or any EF Core package.
2. The Worker **must not** connect to the database. All reads/writes go through the API.
3. The Worker knows only the API's HTTP contract. It has its own DTOs for requests/responses; never expose or share persistence entities.
4. The API is the only process that touches the database, and it owns validation and business rules.
5. Keep API contracts (DTOs) separate from EF Core entities.
6. API and Worker are independent executables; they are deployed and run separately.
7. Do **not** add a `Shared`, `Domain`, or `Application` project unless there is a concrete, demonstrated need. Ask before creating any new project.
8. Prefer simple, readable code over abstractions. Add repositories/interfaces only when they earn their place.

## Components

### Worker (`AutomationDemo.Worker`)
- Runs the scraping flow on a schedule or on demand.
- Uses **Microsoft.Playwright** (not Selenium) to open the target site, navigate, and extract data.
- Playwright guidelines:
  - Use locators (`Page.Locator`, `GetByRole`, `GetByText`, etc.) and rely on Playwright's auto-waiting. Avoid fixed `Task.Delay` waits and fragile CSS/XPath chains.
  - Create one `IPlaywright`/`IBrowser` per run (or reuse safely) and always dispose them; use a fresh `IBrowserContext` per run.
  - Run headless by default; make headless/slow-mo configurable for debugging.
  - On failure, capture a screenshot (and optionally a trace) to a configurable folder and log its path.
  - Browser binaries must be installed (`playwright.ps1 install` after build, or a Playwright base image in Docker).
- Parses and normalizes extracted data into Worker models, then sends them with a typed `HttpClient` (registered via `IHttpClientFactory`).
- Handles timeouts, navigation errors, extraction errors, and API errors in a controlled way; one bad item must not crash the whole run.
- Logs the start, end, item counts, and errors of every run.
- Settings (target URL, schedule, API base URL, headless, timeouts) come from `appsettings.json` / environment variables via the Options pattern. No hard-coded URLs or secrets.

### API (`AutomationDemo.API`)
- Exposes endpoints to receive scraped items and to query stored data and execution history.
- Validates input, applies business rules, and returns clear status codes and problem details on errors.
- Registers Infrastructure services through an extension method (e.g. `builder.Services.AddInfrastructure(configuration)`).
- Remove the template `weatherforecast` endpoint once real endpoints exist.

### Infrastructure (`AutomationDemo.Infrastructure`)
- Holds the EF Core `DbContext`, entity configurations (`IEntityTypeConfiguration<T>`), and migrations.
- Exposes a single DI extension method for the API to call.
- Connection strings come from configuration, never from code.

## Initial data model (proposal, adjust to the chosen site)

```text
ScrapedItem
- Id
- Source
- ExternalId
- Title
- Description
- Price          (optional, depends on the site)
- Url
- ScrapedAt
- CreatedAt
- UpdatedAt

AutomationExecution
- Id
- StartedAt
- FinishedAt
- Status
- ItemsFound
- ItemsProcessed
- ErrorMessage
```

- Use a unique key such as `Source + ExternalId` (or a normalized URL) so repeated runs update instead of duplicating records (idempotent upsert).

## Main flow

1. Worker starts a run (timer or command).
2. (Later) Worker may ask the API for pending tasks or parameters.
3. Worker opens the site with Playwright, navigates, and extracts data.
4. Worker normalizes the data and POSTs it to the API.
5. API validates, applies rules, and persists via Infrastructure.
6. API responds; Worker logs the result and records the execution.

## MVP scope

In scope: one target site, one navigation/extraction flow, one main data type, a locally runnable Worker, an API endpoint to receive data, a relational DB accessed only by the API through EF Core, basic logging and error handling, and a README with run instructions.

Later (do not build unless asked): periodic scheduling, pending-task endpoint, task status tracking, retries with backoff, auth between Worker and API, broader test coverage, multiple sources.

## Stack

| Area | Choice |
|---|---|
| Language / runtime | C# / .NET 9 |
| API | ASP.NET Core Web API |
| Browser automation | Microsoft.Playwright |
| Background execution | Worker Service / `BackgroundService` |
| Communication | HTTP/REST with `HttpClient` |
| Persistence | Entity Framework Core |
| Database | SQL Server or PostgreSQL (open decision) |
| Logging | Built-in structured logging or Serilog |
| Tests | xUnit |
| Containers | Docker + Docker Compose |

## Open decisions (ask before assuming)

- Target website and which fields to extract.
- Database: SQL Server or PostgreSQL.
- Trigger: schedule, API endpoint, or both.
- Whether the API hands tasks to the Worker or the Worker runs a fixed routine in the MVP.
- Authentication between Worker and API.
- Hosting for API, Worker, and database.

## Known pending items in the current code

- The Worker Dockerfile still uses `mcr.microsoft.com/dotnet/runtime:9.0`, which has no browsers. It needs a Playwright-ready base image (matching the `Microsoft.Playwright` package version) or a browser install step.
- `compose.yaml` only defines the Worker; the API and the database still need to be added.
- Infrastructure contains only the template `Class1.cs` (no `DbContext` yet).
- The Worker's `UserSecretsId` still mentions `AutomationDemo.Service`. It is only an identifier; changing it would orphan any existing local user secrets.

## Working conventions

- Code, identifiers, comments, commit messages, and docs in **English**.
- Use `async`/`await` end to end and pass `CancellationToken` through.
- Use constructor injection; keep `Program.cs` files thin.
- Build and test commands: `dotnet build AutomationDemo.sln`, `dotnet test`.
- Make small, focused changes. Explain any change that touches the architecture rules above, and do not break those rules without explicit approval.
- Do not commit secrets, connection strings with passwords, `bin/`, or `obj/`.
