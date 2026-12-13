# TeamFlow Lite — Backend API

A RESTful task and project management API built with **ASP.NET Core Web API and C#**. TeamFlow Lite provides endpoints for creating, viewing, updating, and deleting projects and tasks, with PostgreSQL persistence and a simple project-to-tasks relationship.

## Project overview

TeamFlow Lite is a lightweight task management application. Users can organize work into projects and manage tasks, including each task's current status.

### Core capabilities

- Create, retrieve, update, and delete projects.
- Create, retrieve, update, and delete tasks.
- Assign a task to a project (or leave it unassigned).
- Track task status: `Pending`, `InProgress`, or `Completed`.
- Persist application data in PostgreSQL through Entity Framework Core.
- Validate request DTOs and return appropriate HTTP status codes.
- Separate HTTP controllers from application logic using service interfaces and implementations.
- Configure the frontend origin through CORS settings.
- Run locally or build and run as a Docker container.

## Technology stack

| Area | Technology |
|---|---|
| Language | C# |
| Framework | .NET 10, ASP.NET Core Web API |
| Data access | Entity Framework Core |
| Database provider | Npgsql for PostgreSQL |
| Database | PostgreSQL |
| API documentation | Swagger / Swashbuckle (Development environment) |
| Deployment | Docker; configured for Railway's runtime port |
| API style | REST, JSON, HTTP |

## Architecture

The backend follows a straightforward layered structure:

```text
TeamFlowLite/
├── Controllers/       # HTTP endpoints and response codes
├── DTOs/              # Request models and validation attributes
├── Data/              # EF Core DbContext
├── Migrations/        # Database schema migrations
├── Models/            # Project, TaskItem and task status
├── Services/          # Business logic and service contracts
├── Program.cs         # Dependency injection, database, CORS and middleware
├── Dockerfile         # Multi-stage container build
└── TeamFlowLite.Api.csproj
```

**Request flow:** HTTP request → Controller → Service → AppDbContext / Entity Framework Core → PostgreSQL.

Controllers handle HTTP concerns. Services contain the operations for projects and tasks. Interfaces (`IProjectService`, `ITaskService`) are registered through dependency injection.

## API endpoints

Base path: `/api`

### Projects

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Projects` | Get all projects |
| GET | `/api/Projects/{id}` | Get a project by ID |
| POST | `/api/Projects` | Create a project |
| PUT | `/api/Projects/{id}` | Update a project |
| DELETE | `/api/Projects/{id}` | Delete a project |

Example create-project request:

```json
{
  "name": "Website redesign",
  "description": "Plan and deliver the new company website."
}
```

### Tasks

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Tasks` | Get all tasks |
| GET | `/api/Tasks/{id}` | Get a task by ID |
| POST | `/api/Tasks` | Create a task |
| PUT | `/api/Tasks/{id}` | Update a task |
| DELETE | `/api/Tasks/{id}` | Delete a task |

Example create-task request:

```json
{
  "title": "Prepare project proposal",
  "status": "InProgress",
  "projectId": 1
}
```

Task status values are `Pending`, `InProgress`, and `Completed`. The `projectId` field is optional and may be `null`.

### HTTP responses

The API uses standard HTTP response codes, including:

- `200 OK` — request completed successfully.
- `201 Created` — a resource was created.
- `204 No Content` — a resource was deleted successfully.
- `400 Bad Request` — request validation failed.
- `404 Not Found` — the requested resource does not exist.
- `500 Internal Server Error` — unexpected server error.

## Data model

- **Project**: `Id`, `Name`, `Description`.
- **TaskItem**: `Id`, `Title`, `Status`, optional `ProjectId`.
- **Relationship**: one project can have many tasks. A task can optionally reference one project. Deleting a project cascades to its related tasks.

Entity Framework Core migrations are stored in the `Migrations/` directory.

## Getting started

### Prerequisites

- .NET 10 SDK
- PostgreSQL database
- Git

### 1. Clone the repository

```bash
git clone https://github.com/odilmatov06/TeamFlowLite.git
cd TeamFlowLite
```

### 2. Configure the database connection

Set the connection string using .NET configuration. For example, in PowerShell:

```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=teamflowlite;Username=postgres;Password=YOUR_PASSWORD"
```

Replace the example values with your local PostgreSQL database credentials. Do not commit real credentials or secrets to source control.

### 3. Apply database migrations

If the EF Core command-line tool is not installed:

```bash
dotnet tool install --global dotnet-ef
```

Apply the migrations:

```bash
dotnet ef database update
```

### 4. Run the API

```bash
dotnet restore
dotnet run
```

When running in the Development environment, Swagger UI is enabled by the application. Use the local URL printed in the terminal and append `/swagger` if the launch profile does not open it automatically.

## Configuration

The application reads configuration from standard ASP.NET Core configuration providers.

| Setting | Purpose |
|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string |
| `CORS_ALLOWED_ORIGINS` | Comma-separated list of permitted frontend origins |

For local development, the API allows `http://localhost:4200` by default when `CORS_ALLOWED_ORIGINS` is not set. In production, configure `CORS_ALLOWED_ORIGINS` with the exact deployed frontend origin.

The application expects a database connection string at startup. Keep secrets in environment variables or your hosting provider's secret/configuration settings.

## Deployment

The repository includes a multi-stage `Dockerfile` that restores, publishes, and runs the API using the .NET 10 ASP.NET Core runtime image.

The container entry point listens on Railway's `PORT` environment variable and falls back to port `8080` for local Docker runs.

For a Railway deployment, configure at least:

- `ConnectionStrings__DefaultConnection` — connection string for the PostgreSQL service.
- `CORS_ALLOWED_ORIGINS` — deployed frontend origin, without a trailing slash.

After deployment, check the service logs and verify the API can connect to PostgreSQL. Apply any pending EF Core migrations as part of the deployment/release process before relying on a changed database schema.

**Production note:** Swagger middleware is currently enabled only in Development. It is not exposed by this application in Production.

## Related repository

- [TeamFlow Lite Frontend (Angular)](https://github.com/odilmatov06/TeamFlowLite-Frontend)

## AI-assisted development

AI tools were used as development support during parts of the project, particularly for learning, troubleshooting, and frontend-related work. The backend implementation, integration, configuration, and verification should be explained based on the actual code and work completed by the project author.

## Current scope

This repository contains the backend API. Authentication, authorization, user accounts, roles, automated test coverage, and pagination are not described as implemented features in this README.

## License

No license has been specified for this repository.
