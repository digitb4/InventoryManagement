# InventoryManagement

Clean-state inventory management API with proper CQRS-lite layering, full input validation, and comprehensive xUnit test suite.

## Stack

- C# / .NET 8
- Entity Framework Core (in-memory provider)
- FluentValidation
- xUnit + Moq + FluentAssertions

## Architecture

```
InventoryManagement.Api        → Controllers, DTOs, Validators (presentation)
InventoryManagement.Core       → Entities, Interfaces, Services (domain)
InventoryManagement.Infrastructure → DbContext, Repositories (persistence)
```

Proper layering: Controller → Service → Repository (one-way dependencies only).

## Building

```bash
dotnet build
```

## Running

```bash
dotnet run --project src/InventoryManagement.Api
```

## Testing

```bash
dotnet test --collect:"XPlat Code Coverage"
```

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | /api/products | List all active products |
| GET | /api/products/{id} | Get product by ID |
| POST | /api/products | Create new product |
| PUT | /api/products/{id} | Update product details |
| POST | /api/products/{id}/stock | Adjust stock level |
| GET | /api/products/low-stock | Get low-stock products |
| DELETE | /api/products/{id} | Deactivate product |
| GET | /health | Health check |
