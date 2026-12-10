# Rent Manager – Required Feature Scope

This is the approved functional scope for the single-company Rent Manager rebuild. The menu terminology follows the reference screenshots supplied by the user. All listed modules are required; they will be implemented in stages.

## File

- Lists
- Details of Owner
- Buildings Data
- Units Data
- Details of Lessee
- Chart of Account

## Rental

- Rental
- Modify the values rental
- Processing receipts
- Collection of rents
- Invoices
- Water and Electro
- Contracts Renewal
- Contracts update inquiry
- Evacuation Requests
- Evacuation

## Transaction

- Data issues

## Maintenance

- Data maintenance contracts
- Maintenance Tr.
- Exec Maintenance Order

## Inquiry

- Units Query - Tree
- Contracts Query
- Query on the collection of rents
- Inquire Maintenance orders
- Inquire Cases data
- Invoices Inquiry
- Alerts

## Reports

- Details of Owner Report
- Buildings Report
- Tenants Report
- Report data contracts
- Report collecting rents
- Report Uncollected Rents and Cases data report
- Report Designer
- Reports Setting

## Platform requirements

- One company, with multiple owners, buildings, units and lessees managed by that company.
- Windows desktop client installed on each authorised computer.
- One central ASP.NET Core API and SQL Server database.
- Desktop clients communicate with the API over HTTPS; they do not connect directly to SQL Server.
- Role-based access, audit history, printable/exportable documents, and backup/restore.
- No migration of records or business logic from the old application.

## Delivery stages

1. **Platform foundation:** .NET 10 solution, API, desktop shell, secure authentication and server connectivity.
2. **Master data:** owner, building, unit, lessee and chart-of-account database model and CRUD screens.
3. **Rental operations:** agreements, rent schedules, rent changes, receipts, collections, invoices, utilities, renewals and evacuation workflow.
4. **Transactions and maintenance:** issue tracking, maintenance contracts, work orders and execution.
5. **Inquiry and alerts:** searchable operational views and configurable alerts.
6. **Reports:** all listed reports, report settings and report designer.
7. **Production readiness:** permissions, audit trail, installer, deployment guide, backup and restore testing.

A menu item is not considered complete merely because it appears in the desktop navigation. It must have working screens, validation, API operations, persistence and appropriate tests.
