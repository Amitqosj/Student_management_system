# Student Management System

REST API for managing students, built with ASP.NET Core in a layered architecture. It uses SQL Server (LocalDB by default), Entity Framework Core, JWT authentication, Swagger UI, and AutoMapper.

## Features

- **CRUD** operations for students (list, get by id, create, update, delete)
- **JWT Bearer** authentication (student endpoints require a valid token)
- **Swagger / OpenAPI** at `/swagger/index.html` (root `/` redirects to Swagger UI)
- **Global exception handling** middleware
- **Clean architecture**: API → Application → Infrastructure → Core

## Solution structure

| Project | Role |
|---------|------|
| **StudentManagement.API** | HTTP entry point, controllers, JWT options and token service, Swagger, middleware |
| **StudentManagement.Application** | DTOs, service interfaces and implementations, AutoMapper profiles |
| **StudentManagement.Infrastructure** | EF Core `DbContext`, repositories, SQL Server migrations |
| **StudentManagement.Core** | Domain entities (e.g. `Student`) |

```text
StudentManagementSystem/
├── StudentManagement.API
├── StudentManagement.Application
├── StudentManagement.Infrastructure
├── StudentManagement.Core
└── StudentManagementSystem.slnx
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) or **SQL Server LocalDB** (default connection string targets LocalDB)
- Optional: Visual Studio 2022 / VS Code / Rider

If the repo includes `global.json`, the listed SDK version should be installed, or adjust `rollForward` / version to match your machine.

## Configuration

Settings live in `StudentManagement.API/appsettings.json` (and optionally `appsettings.Development.json`, which is gitignored for local overrides).

| Key | Purpose |
|-----|---------|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `Jwt:SecretKey` | Symmetric key for signing JWTs (use a long random secret in production) |
| `Jwt:ExpiryMinutes` | Access token lifetime |

For production or public repositories, use **environment variables**, **Azure Key Vault**, or **User Secrets** instead of committing real secrets. Example (PowerShell):

```powershell
cd StudentManagement.API
dotnet user-secrets set "Jwt:SecretKey" "your-long-random-secret-key-here"
```

## Database setup

From the solution folder, apply migrations (creates/updates the database):

```powershell
dotnet ef database update --project StudentManagement.Infrastructure --startup-project StudentManagement.API
```

Add a new migration after model changes:

```powershell
dotnet ef migrations add <MigrationName> --project StudentManagement.Infrastructure --startup-project StudentManagement.API
```

Ensure the `dotnet-ef` tool is available:

```powershell
dotnet tool install --global dotnet-ef
```

## Run the API

```powershell
cd StudentManagement.API
dotnet run
```

Or open `StudentManagementSystem.slnx` in your IDE and start the **StudentManagement.API** profile.

Default URLs (see `Properties/launchSettings.json`):

- HTTPS: `https://localhost:7187`
- HTTP: `http://localhost:5003`

After the app starts:

- **Swagger UI:** [https://localhost:7187/swagger/index.html](https://localhost:7187/swagger/index.html) (or `/swagger/index.html` on your chosen URL)
- **OpenAPI JSON:** `/swagger/v1/swagger.json`

## API overview

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `POST` | `/api/Auth/login` | Anonymous | Returns a JWT (empty body is fine) |
| `GET` | `/api/Student` | Bearer | List all students |
| `GET` | `/api/Student/{id}` | Bearer | Get one student |
| `POST` | `/api/Student` | Bearer | Create student |
| `PUT` | `/api/Student` | Bearer | Update student |
| `DELETE` | `/api/Student/{id}` | Bearer | Delete student |

### Using JWT in Swagger

1. Open Swagger UI.
2. Call **POST** `/api/Auth/login` and execute (no request body required).
3. Copy the `token` from the response.
4. Click **Authorize**, enter only the token value (Swagger adds the `Bearer` prefix), then **Authorize**.

## Build

```powershell
dotnet build StudentManagementSystem.slnx
```

## Tech stack

- ASP.NET Core 8 Web API
- Entity Framework Core 8 (SQL Server)
- AutoMapper
- Swashbuckle (Swagger UI)
- JWT Bearer authentication

## License

Use and modify as needed for your assignment or project. Add a license file if you publish the repository publicly.
