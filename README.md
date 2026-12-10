# Rent Manager

A new multi-computer rental management system built from a clean .NET 10 solution.

## Architecture
- **Desktop client:** WPF on .NET 10 for Windows PCs.
- **Application server:** ASP.NET Core Web API hosted on the office server.
- **Database:** SQL Server on the office server; desktop clients never connect directly to SQL Server.
- **Network:** HTTPS from each desktop to the API. For access from outside the office, use a private VPN; do not expose SQL Server to the public internet.

## Repository layout
- `src/RentManager.Api` — server-side API.
- `src/RentManager.Desktop` — Windows desktop client.
- `docs/ARCHITECTURE.md` — deployment and design decisions.

## Prerequisites
- .NET 10 SDK
- Visual Studio 2026 or a compatible .NET 10 SDK environment
- SQL Server 2022 or a supported SQL Server edition

## Current implementation
- API health endpoint checks both API availability and SQL Server connectivity.
- Desktop client accepts the office API address and tests the server connection.
- The API reads its database connection string from configuration. Do not commit real passwords or production secrets.
- No old application code or database records are part of this project.

## Configure the office API
Set the connection string on the server using an environment variable (PowerShell example):

```powershell
$env:ConnectionStrings__RentManager = "Server=YOUR_SQL_SERVER;Database=RentManager;User Id=YOUR_APP_USER;Password=YOUR_SECRET;Encrypt=True;TrustServerCertificate=False"
dotnet run --project src/RentManager.Api
```

For a production installation, store secrets securely, use a trusted TLS certificate, and run the API as a managed Windows service or behind IIS. Use a dedicated SQL login with only the permissions the application needs.

## Configure each desktop client
Edit `src/RentManager.Desktop/appsettings.json` before publishing or installing the client. Set `Api:BaseUrl` to the HTTPS address of the office API server.

## Build
```powershell
dotnet restore RentManager.sln
dotnet build RentManager.sln --configuration Release
```

The project is being built in small, testable stages. Authentication, database migrations, rental modules and the installer are not implemented yet.
