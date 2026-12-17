# AI Invoice Processing

An invoice processing application built with C#, ASP.NET Core, Entity Framework Core, and SQL Server.

The project demonstrates a backend workflow for uploading invoices, extracting invoice information, validating data, and managing invoice approvals.

## Current Features

- PDF invoice upload through REST API
- File extension and upload size validation
- Mock invoice data extraction
- Invoice status management
- Approve and reject workflows
- SQL Server persistence using Entity Framework Core
- Swagger / OpenAPI documentation
- Domain unit tests

## Architecture

The backend follows Clean Architecture principles.

```text
backend/
├── AiInvoice.Api/
├── AiInvoice.Application/
├── AiInvoice.Domain/
└── AiInvoice.Infrastructure/

tests/
└── AiInvoice.Domain.Tests/
```

## Technology Stack

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- Microsoft SQL Server 2025
- Swagger / OpenAPI
- xUnit

## Invoice Processing Workflow

1. Upload a PDF invoice.
2. Validate the uploaded file.
3. Extract invoice information.
4. Store invoice data in SQL Server.
5. Retrieve invoices for review.
6. Approve or reject invoices.

**Note:** Extraction currently uses mock data. Real PDF parsing and AI-powered extraction are planned.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/health` | Health check |
| POST | `/api/invoices` | Upload invoice |
| GET | `/api/invoices` | Get all invoices |
| GET | `/api/invoices/{id}` | Get invoice by ID |
| POST | `/api/invoices/{id}/approve` | Approve invoice |
| POST | `/api/invoices/{id}/reject` | Reject invoice |

## Local Development

### Prerequisites

- .NET 10 SDK
- Docker Desktop
- SQL Server 2025

### Database Configuration

Create a database named `AiInvoiceDb`.

Configure the database connection string using .NET User Secrets. Do not commit passwords or credentials.

### Apply Database Migrations

```bash
dotnet ef database update \
  --project backend/AiInvoice.Infrastructure/AiInvoice.Infrastructure.csproj \
  --startup-project backend/AiInvoice.Api/AiInvoice.Api.csproj
```

### Run the API

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run \
  --project backend/AiInvoice.Api/AiInvoice.Api.csproj \
  --urls http://localhost:5000
```

Swagger UI: http://localhost:5000/swagger/index.html

### Run Tests

```bash
dotnet test backend/AiInvoice.slnx
```

## Roadmap

- [ ] Real PDF text extraction
- [ ] AI-powered invoice data extraction
- [ ] Invoice validation and duplicate detection
- [ ] Integration tests
- [ ] Angular frontend
- [ ] Invoice review and approval dashboard
- [ ] Export processed invoice data
- [ ] Docker Compose development setup

## Project Status

Under active development.
