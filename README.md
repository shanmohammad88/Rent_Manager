# Rent Manager

A new multi-computer rental management system built from a clean .NET 10 solution. This branch is an independent rebuild; the old `master` branch is not changed.

## Architecture

- **Desktop client:** WPF on .NET 10 for Windows PCs.
- **Application server:** ASP.NET Core Web API hosted on the office server.
- **Database:** SQL Server on the office server. Desktop clients never connect directly to SQL Server.
- **Network:** HTTPS from each desktop to the API. For offsite access, use a private VPN. Do not expose SQL Server to the public internet.

## Required application modules

The complete required menu and delivery plan are recorded in [docs/FEATURE-SCOPE.md](docs/FEATURE-SCOPE.md). It includes every visible module from the supplied reference screenshots: File, Rental, Transaction, Maintenance, Inquiry and Reports.

## Implemented in this branch

- Initial master-data entities and SQL model configuration for Owners, Buildings, Rental Units, Lessees and Chart of Accounts.
- Unique codes and parent/child relationships are configured for the initial master-data schema.

- API health endpoint checks SQL Server connectivity.
- Desktop client can test the office API connection.
- ASP.NET Core Identity user model with GUID identifiers.
- Password policy: at least 12 characters, uppercase, lowercase, number and symbol.
- Login endpoint issues 60-minute JWT access tokens.
- Login throttling: five attempts per minute per client IP; Identity lockout after five failed password attempts for ten minutes.
- Authenticated `/api/auth/me` endpoint verifies the current session.
- Desktop sign-in screen calls the login endpoint and verifies the session. The access token is kept in memory only and cleared when the desktop app closes.
- Initial roles are created automatically after the database schema has been migrated: `Administrator`, `Manager` and `Staff`.
- Optional first-administrator bootstrap uses protected server environment variables. No public registration endpoint exists.

## 1. Prepare the server

Install the .NET 10 Hosting Bundle/runtime required by your chosen Windows hosting method and install SQL Server. Create a dedicated SQL Server database and a least-privilege application login. Use a trusted TLS certificate for the API.

Set the connection string in PowerShell on the server or migration workstation. Replace every placeholder; do not paste a real password into GitHub or this README.

```powershell
$env:ConnectionStrings__RentManager = "Server=YOUR_SQL_SERVER;Database=RentManager;User Id=YOUR_APP_USER;Password=YOUR_SECRET;Encrypt=True;TrustServerCertificate=False"
```

For a local SQL Server instance, use its actual instance name and an appropriate secure authentication method.

## 2. Create and apply the first database migration

Install the EF Core command-line tool once:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

With `ConnectionStrings__RentManager` set in the same PowerShell session, run these commands from the repository root:

```powershell
dotnet restore RentManager.sln
dotnet ef migrations add InitialIdentitySchema --project src/RentManager.Api --startup-project src/RentManager.Api --output-dir Data/Migrations
dotnet ef database update --project src/RentManager.Api --startup-project src/RentManager.Api
```

The design-time context factory reads the connection string from the environment. The migration creates the fresh ASP.NET Core Identity schema; it does not import any old application data.

Commit the generated migration files to this branch. The API intentionally refuses to start against a configured database if migrations are missing or pending.

## 3. Create the first administrator

Set all three bootstrap values on the API server. Use a unique email and a strong password that satisfies the password policy. Store the password in a protected secret store or secured service environment—not in source code.

```powershell
$env:BootstrapAdmin__Email = "admin@your-company.example"
$env:BootstrapAdmin__DisplayName = "System Administrator"
$env:BootstrapAdmin__Password = "REPLACE_WITH_A_UNIQUE_STRONG_PASSWORD"
```

Also configure the JWT values. Generate a random signing key:

```powershell
$bytes = New-Object byte[] 48
[System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
$jwtKey = [Convert]::ToBase64String($bytes)
$jwtKey
```

Set the generated value securely, then configure issuer and audience:

```powershell
$env:Jwt__Issuer = "RentManager.Api"
$env:Jwt__Audience = "RentManager.Desktop"
$env:Jwt__SigningKey = $jwtKey
```

Start the API after the migration has been applied:

```powershell
dotnet run --project src/RentManager.Api
```

On startup, the API creates the three standard roles and creates the first administrator only if the configured email does not already exist. If the account exists, the bootstrap process does not reset its password. After successful provisioning, remove the bootstrap password from the server environment/secret configuration. Keep the JWT signing key private; rotating it invalidates existing sessions.

## 4. Connect each Windows desktop

Edit `src/RentManager.Desktop/appsettings.json` before publishing, or enter the server URL in the app:

```json
{
  "Api": {
    "BaseUrl": "https://rent-server.your-company.example"
  }
}
```

Build the solution:

```powershell
dotnet restore RentManager.sln
dotnet build RentManager.sln --configuration Release --no-restore
```

Open the desktop app, test the server connection, then sign in with the administrator account. Install the same desktop build on each authorised PC. Configure the office firewall to allow HTTPS to the API server only; SQL Server should remain private to the server/network.

## Security and operational notes

- Never put the SQL Server connection string or JWT signing key in the desktop app.
- Use HTTPS with a trusted certificate. Do not disable certificate validation in production.
- Use VPN for remote access; do not publish SQL Server to the internet.
- Keep daily database backups on separate storage and test restores.
- Create named user accounts for staff and assign the least-privilege role.
- The current desktop authentication screen verifies login but is not yet a full rental-management workspace. Master-data API endpoints and desktop screens, rental agreements, rent schedules, payments, invoices, utility billing, maintenance workflows, inquiry screens, reports, user-management UI, and installer packaging are still future implementation stages. The domain entities are not usable by staff until migrations, API operations and screens are implemented and tested.

## Branch safety

All work is on `rebuild/dotnet10-client-server`. The existing `master` branch and its files are left untouched.
