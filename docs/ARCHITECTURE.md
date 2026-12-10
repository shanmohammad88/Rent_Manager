# Rent Manager — Architecture and Deployment Plan

## Confirmed decisions
- Installable Windows desktop application.
- Application and database hosted on an office server.
- Fresh database; no existing records are migrated.
- Multiple desktop PCs share one database through the application server.

## Topology
```text
Windows Desktop Clients ── HTTPS ──> ASP.NET Core Web API ──> SQL Server
```

The desktop client contains presentation logic only. It must not contain SQL credentials or connect directly to SQL Server. Authorization, validation, business rules and database access live on the API.

## Technology
| Layer | Choice |
|---|---|
| Desktop | .NET 10 WPF |
| API | ASP.NET Core Web API (.NET 10) |
| Data access | Entity Framework Core 10 |
| Database | SQL Server |
| Authentication | ASP.NET Core Identity + secure bearer tokens |
| Reports | QuestPDF |
| Installer | MSIX or Inno Setup |

## Office deployment
1. Give the server a reserved/static private LAN address and stable DNS name.
2. Install and patch a supported Windows Server version.
3. Install SQL Server; allow database network access only from the API host.
4. Deploy the API as an ASP.NET Core service behind HTTPS (IIS is the initial Windows option).
5. Store the connection string in protected server-side configuration. Never commit credentials.
6. Install the desktop package on each authorized Windows PC and configure its API URL.
7. Back up the database daily to separate storage and test restoration.
8. For off-site access, use a private VPN. Never publish SQL Server directly to the internet.

## Initial domain modules
1. Properties and buildings
2. Units
3. Tenants
4. Rental agreements
5. Rent charges and payments, including partial payments
6. Expenses and maintenance
7. Reports and receipts
8. Users, roles and audit trail

## Security and reliability
- Passwords must be securely hashed; never store plaintext.
- Enforce authorization on the API, not only in the desktop UI.
- Validate requests and use decimal types for money.
- Use versioned EF Core migrations, not ad-hoc startup SQL.
- Never log passwords, tokens or sensitive identity documents.
- Configure TLS certificates trusted by office PCs.
- A remote desktop client cannot reach an office server unless VPN/private routing is configured.

## Delivery sequence
1. Clean solution structure and architecture baseline.
2. API and WPF projects; verify builds.
3. SQL Server connectivity and EF Core migrations.
4. Identity, roles and secure first-admin provisioning.
5. Properties/buildings and units.
6. Tenants and rental agreements.
7. Rent ledger, payments, receipts and overdue calculations.
8. Expenses, reports and audit trail.
9. Installer, office deployment, upgrades and recovery tests.
