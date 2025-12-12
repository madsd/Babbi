# Babbi Development Guidelines

Auto-generated from all feature plans. Last updated: 2025-12-12

## Active Technologies
- .NET (latest stable; pin via `global.json`) + .NET Aspire (latest stable; pin package versions) + .NET Aspire AppHost, ASP.NET Core (API), Blazor Web App (frontend), Microsoft Agent Framework (.NET; prerelease allowed), Azure SDK (Storage Tables/Blobs) (001-language-avatar-chat)
- Azure Storage Tables (entities) + Azure Blob Storage (optional artifacts); local dev uses Azurite (started externally; app consumes only connection string) (001-language-avatar-chat)

## Project Structure

```text
src/
├── Babbi.AppHost/
├── Babbi.ServiceDefaults/
├── Babbi.ApiService/
└── Babbi.Web/

specs/
└── 001-language-avatar-chat/
```

## Commands

- Restore and run (Aspire): `dotnet restore` then `dotnet run --project src/Babbi.AppHost`
- Azurite: started externally; provide connection string via `ConnectionStrings__Storage`

## Code Style

.NET (latest stable; pin via `global.json`) + .NET Aspire (latest stable; pin package versions): Follow standard conventions

## Recent Changes
- 001-language-avatar-chat: Added .NET (latest stable; pin via `global.json`) + .NET Aspire (latest stable; pin package versions) + .NET Aspire AppHost, ASP.NET Core (API), Blazor Web App (frontend), Microsoft Agent Framework (.NET; prerelease allowed), Azure SDK (Storage Tables/Blobs)

<!-- MANUAL ADDITIONS START -->
<!-- MANUAL ADDITIONS END -->
