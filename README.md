# Rent Manager (rebuild)

A fresh multi-computer rental management system built with .NET 10.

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

## Current status
This branch starts the clean rebuild. The existing WinForms application remains on `master` as a reference; it is not used by the new solution. The new database will be created through versioned EF Core migrations in a later step.

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the deployment plan.
