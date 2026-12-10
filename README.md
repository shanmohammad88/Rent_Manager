# Rent Manager

A new multi-computer rental management system built from a clean .NET 10 solution.

## Architecture
- **Desktop client:** WPF on .NET 10 for Windows PCs.
- **Application server:** ASP.NET Core Web API hosted on the office server.
- **Database:** SQL Server on the office server; desktop clients never connect directly to SQL Server.
- **Network:** HTTPS from each desktop to the API. For access from outside the office, use a private VPN; do not expose SQL Server to the public internet.

## Current implementation
- API health endpoint checks SQL Server connectivity.
- Desktop client can test its connection to the office API.
- ASP.NET Core Identity user model with GUID identifiers.
- Password policy requires 12 characters with uppercase, lowercase, number and symbol.
- Login uses 60-minute JWT bearer access tokens.
- Failed login attempts are rate-limited; Identity lockout is configured after repeated failures.
- Authenticated `/api/auth/me` endpoint returns the current account and assigned roles.
- There is no public user-registration endpoint. Administrator-only user provisioning is planned with the database bootstrap step.
- No old application code or database records are part of this project.

## Server configuration
Set these values in the API host's protected environment or secret store. Never commit real secrets.

PowerShell example for a test session:

```powershell
$env:ConnectionStrings__RentManager = "Server=YOUR_SQL_SERVER;Database=RentManager;User Id=YOUR_APP_USER;Password=YOUR_SECRET;Encrypt=True;TrustServerCertificate=False"
$env:Jwt__Issuer = "RentManager.Api"
$env:Jwt__Audience = "RentManager.Desktop"
$env:Jwt__SigningKey = "REPLACE_WITH_A_RANDOM_SECRET_AT_LEAST_32_BYTES_LONG"
dotnet run --project src/RentManager.Api
```

Generate a strong signing key rather than using the example text:

```powershell
$bytes = New-Object byte[] 48
[System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
[Convert]::ToBase64String($bytes)
```

Copy the generated value into the protected `Jwt__SigningKey` environment variable. Keep it private. Use the same value across API instances that validate the same tokens. Rotate it deliberately because rotation invalidates existing tokens.

The SQL Server connection string and JWT signing key belong only on the API host. Use a dedicated SQL login with least-privilege permissions and a trusted TLS certificate.

## Desktop client
Edit `src/RentManager.Desktop/appsettings.json` before publishing. Set `Api:BaseUrl` to the HTTPS address of the office API server.

## Build
```powershell
dotnet restore RentManager.sln
dotnet build RentManager.sln --configuration Release --no-restore
```

## Not implemented yet
Database migrations and first-admin provisioning are next. Login will not work until the Identity tables exist and an administrator account has been provisioned. Property, unit, tenant, agreement and payment modules follow after that.
