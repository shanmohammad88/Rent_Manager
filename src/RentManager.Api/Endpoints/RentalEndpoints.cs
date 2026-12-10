using Microsoft.EntityFrameworkCore;
using RentManager.Api.Data;
using RentManager.Api.Models;

namespace RentManager.Api.Endpoints;

public static class RentalEndpoints
{
    public static IEndpointRouteBuilder MapRentalEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/rental").RequireAuthorization();

        group.MapGet("/contracts", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.RentalContracts.AsNoTracking()
                .Include(x => x.Unit).ThenInclude(x => x!.Building)
                .Include(x => x.Lessee)
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new ContractDto(x.Id, x.ContractNumber, x.UnitId,
                    x.Unit!.Building!.Name, x.Unit.UnitCode, x.LesseeId, x.Lessee!.FullName,
                    x.StartDate, x.EndDate, x.MonthlyRent, x.SecurityDeposit, x.RentDueDay, x.Status))
                .ToListAsync(ct)));

        group.MapPost("/contracts", async (ContractInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.ContractNumber) || input.UnitId == Guid.Empty ||
                input.LesseeId == Guid.Empty || input.EndDate < input.StartDate ||
                input.MonthlyRent <= 0 || input.SecurityDeposit < 0 || input.RentDueDay is < 1 or > 28)
                return Results.BadRequest(new { message = "Enter a contract number, unit, lessee, valid dates, positive rent, non-negative deposit and due day 1–28." });
            if (!await db.RentalUnits.AnyAsync(x => x.Id == input.UnitId && x.IsActive, ct))
                return Results.BadRequest(new { message = "The selected unit is not active." });
            if (!await db.Lessees.AnyAsync(x => x.Id == input.LesseeId && x.IsActive, ct))
                return Results.BadRequest(new { message = "The selected lessee is not active." });
            if (await db.RentalContracts.AnyAsync(x => x.ContractNumber == input.ContractNumber.Trim(), ct))
                return Results.Conflict(new { message = "Contract number already exists." });
            var occupied = await db.RentalContracts.AnyAsync(x => x.UnitId == input.UnitId &&
                x.Status == "Active" && x.StartDate <= input.EndDate && x.EndDate >= input.StartDate, ct);
            if (occupied) return Results.Conflict(new { message = "This unit already has an overlapping active contract." });
            var contract = new RentalContract
            {
                ContractNumber = input.ContractNumber.Trim(), UnitId = input.UnitId, LesseeId = input.LesseeId,
                StartDate = input.StartDate, EndDate = input.EndDate, MonthlyRent = input.MonthlyRent,
                SecurityDeposit = input.SecurityDeposit, RentDueDay = input.RentDueDay,
                Status = "Active", Terms = string.IsNullOrWhiteSpace(input.Terms) ? null : input.Terms.Trim()
            };
            db.RentalContracts.Add(contract);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/rental/contracts/{contract.Id}", new { contract.Id, contract.ContractNumber, contract.Status });
        }).RequireAuthorization(p => p.RequireRole("Administrator", "Manager"));

        group.MapGet("/charges", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.RentCharges.AsNoTracking().Include(x => x.Contract)
                .OrderByDescending(x => x.DueDate)
                .Select(x => new ChargeDto(x.Id, x.ChargeNumber, x.ContractId,
                    x.Contract!.ContractNumber, x.ChargeDate, x.DueDate, x.Description,
                    x.Amount, x.PaidAmount, x.Amount - x.PaidAmount, x.Status)).ToListAsync(ct)));

        group.MapPost("/charges", async (ChargeInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (input.ContractId == Guid.Empty || string.IsNullOrWhiteSpace(input.ChargeNumber) ||
                string.IsNullOrWhiteSpace(input.Description) || input.Amount <= 0 || input.DueDate < input.ChargeDate)
                return Results.BadRequest(new { message = "Enter a contract, unique charge number, description, positive amount and valid dates." });
            if (!await db.RentalContracts.AnyAsync(x => x.Id == input.ContractId && x.Status == "Active", ct))
                return Results.BadRequest(new { message = "The contract is not active." });
            if (await db.RentCharges.AnyAsync(x => x.ChargeNumber == input.ChargeNumber.Trim(), ct))
                return Results.Conflict(new { message = "Charge number already exists." });
            var charge = new RentCharge { ContractId = input.ContractId, ChargeNumber = input.ChargeNumber.Trim(),
                ChargeDate = input.ChargeDate, DueDate = input.DueDate, Description = input.Description.Trim(),
                Amount = input.Amount, Status = "Unpaid" };
            db.RentCharges.Add(charge);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/rental/charges/{charge.Id}", new { charge.Id, charge.ChargeNumber, charge.Amount, charge.Status });
        }).RequireAuthorization(p => p.RequireRole("Administrator", "Manager"));

        group.MapGet("/receipts", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.RentReceipts.AsNoTracking().Include(x => x.Contract)
                .OrderByDescending(x => x.ReceiptDate)
                .Select(x => new ReceiptDto(x.Id, x.ReceiptNumber, x.ContractId,
                    x.Contract!.ContractNumber, x.ReceiptDate, x.Amount, x.PaymentMethod, x.ReferenceNumber))
                .ToListAsync(ct)));

        group.MapPost("/receipts", async (ReceiptInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (input.ContractId == Guid.Empty || string.IsNullOrWhiteSpace(input.ReceiptNumber) ||
                input.Amount <= 0 || string.IsNullOrWhiteSpace(input.PaymentMethod))
                return Results.BadRequest(new { message = "Enter contract, receipt number, positive amount and payment method." });
            if (await db.RentReceipts.AnyAsync(x => x.ReceiptNumber == input.ReceiptNumber.Trim(), ct))
                return Results.Conflict(new { message = "Receipt number already exists." });
            var contract = await db.RentalContracts.FirstOrDefaultAsync(x => x.Id == input.ContractId, ct);
            if (contract is null) return Results.BadRequest(new { message = "Contract not found." });
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            var receipt = new RentReceipt { ContractId = input.ContractId, ReceiptNumber = input.ReceiptNumber.Trim(),
                ReceiptDate = input.ReceiptDate, Amount = input.Amount, PaymentMethod = input.PaymentMethod.Trim(),
                ReferenceNumber = string.IsNullOrWhiteSpace(input.ReferenceNumber) ? null : input.ReferenceNumber.Trim(),
                Notes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim() };
            db.RentReceipts.Add(receipt);
            var remaining = input.Amount;
            var charges = await db.RentCharges.Where(x => x.ContractId == input.ContractId && x.Amount > x.PaidAmount)
                .OrderBy(x => x.DueDate).ThenBy(x => x.ChargeDate).ToListAsync(ct);
            foreach (var charge in charges)
            {
                if (remaining <= 0) break;
                var due = charge.Amount - charge.PaidAmount;
                var applied = Math.Min(remaining, due);
                charge.PaidAmount += applied;
                charge.Status = charge.PaidAmount >= charge.Amount ? "Paid" : "PartiallyPaid";
                receipt.Allocations.Add(new ReceiptAllocation { RentChargeId = charge.Id, Amount = applied });
                remaining -= applied;
            }
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return Results.Created($"/api/rental/receipts/{receipt.Id}",
                new { receipt.Id, receipt.ReceiptNumber, receipt.Amount, allocatedAmount = input.Amount - remaining, unallocatedAdvance = remaining });
        }).RequireAuthorization(p => p.RequireRole("Administrator", "Manager"));

        group.MapPost("/generate-monthly-charges", async (MonthlyChargeGenerationInput input,
            RentManagerDbContext db, CancellationToken ct) =>
        {
            if (input.Year is < 2000 or > 2100 || input.Month is < 1 or > 12)
                return Results.BadRequest(new { message = "Provide a valid billing year and month." });
            var periodStart = new DateOnly(input.Year, input.Month, 1);
            var periodEnd = periodStart.AddMonths(1).AddDays(-1);
            await using var transaction = await db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable, ct);
            var contracts = await db.RentalContracts.Where(x => x.Status == "Active" &&
                x.StartDate <= periodEnd && x.EndDate >= periodStart).ToListAsync(ct);
            var created = new List<object>();
            foreach (var contract in contracts)
            {
                var periodKey = $"{input.Year:D4}-{input.Month:D2}";
                var exists = await db.RentCharges.AnyAsync(x => x.ContractId == contract.Id &&
                    x.BillingPeriod == periodKey, ct);
                if (exists) continue;
                var daysInMonth = DateTime.DaysInMonth(input.Year, input.Month);
                var dueDay = Math.Min(contract.RentDueDay, daysInMonth);
                var charge = new RentCharge
                {
                    ContractId = contract.Id,
                    ChargeNumber = $"MR-{contract.Id.ToString("N")[..12]}-{input.Year:D4}{input.Month:D2}",
                    BillingPeriod = periodKey,
                    ChargeDate = periodStart,
                    DueDate = new DateOnly(input.Year, input.Month, dueDay),
                    Description = $"Monthly rent - {periodKey}",
                    Amount = contract.MonthlyRent,
                    Status = "Unpaid"
                };
                db.RentCharges.Add(charge);
                created.Add(new { contract.Id, contract.ContractNumber, charge.ChargeNumber, charge.Amount });
            }
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return Results.Ok(new { period = $"{input.Year:D4}-{input.Month:D2}",
                contractsChecked = contracts.Count, chargesCreated = created.Count, charges = created });
        }).RequireAuthorization(p => p.RequireRole("Administrator", "Manager"));

        group.MapGet("/dashboard", async (RentManagerDbContext db, CancellationToken ct) =>
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var activeContracts = await db.RentalContracts.CountAsync(x => x.Status == "Active", ct);
            var activeUnits = await db.RentalUnits.CountAsync(x => x.IsActive, ct);
            var unpaid = await db.RentCharges.Where(x => x.Amount > x.PaidAmount)
                .SumAsync(x => (decimal?)(x.Amount - x.PaidAmount), ct) ?? 0m;
            var overdue = await db.RentCharges.Where(x => x.DueDate < today && x.Amount > x.PaidAmount)
                .SumAsync(x => (decimal?)(x.Amount - x.PaidAmount), ct) ?? 0m;
            var collected = await db.RentReceipts.Where(x => x.ReceiptDate.Month == today.Month &&
                x.ReceiptDate.Year == today.Year).SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
            return Results.Ok(new { asOf = today, activeContracts, activeUnits, outstandingRent = unpaid,
                overdueRent = overdue, receiptsThisMonth = collected });
        });


        group.MapPatch("/contracts/{id:guid}/status", async (Guid id, ContractStatusInput input,
            RentManagerDbContext db, CancellationToken ct) =>
        {
            if (!new[] { "Active", "Terminated", "Expired" }.Contains(input.Status))
                return Results.BadRequest(new { message = "Status must be Active, Terminated or Expired." });
            var contract = await db.RentalContracts.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (contract is null) return Results.NotFound();
            if (contract.Status == "Terminated" || contract.Status == "Expired")
                return Results.Conflict(new { message = "A terminated or expired contract cannot be reactivated." });
            if (input.Status == "Active")
            {
                var conflict = await db.RentalContracts.AnyAsync(x => x.Id != id && x.UnitId == contract.UnitId &&
                    x.Status == "Active" && x.StartDate <= contract.EndDate && x.EndDate >= contract.StartDate, ct);
                if (conflict) return Results.Conflict(new { message = "Another active contract overlaps this unit and period." });
            }
            contract.Status = input.Status;
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { contract.Id, contract.ContractNumber, contract.Status });
        }).RequireAuthorization(p => p.RequireRole("Administrator", "Manager"));

        group.MapGet("/invoices", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.RentalInvoices.AsNoTracking().Include(x => x.Contract)
                .OrderByDescending(x => x.InvoiceDate).Select(x => new InvoiceDto(x.Id, x.InvoiceNumber,
                    x.ContractId, x.Contract!.ContractNumber, x.RentChargeId, x.InvoiceDate, x.DueDate,
                    x.Subtotal, x.TaxAmount, x.TotalAmount, x.Status)).ToListAsync(ct)));

        group.MapPost("/invoices", async (InvoiceInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.InvoiceNumber) || input.ContractId == Guid.Empty ||
                input.Subtotal < 0 || input.TaxAmount < 0 || input.DueDate < input.InvoiceDate ||
                input.Subtotal + input.TaxAmount <= 0)
                return Results.BadRequest(new { message = "Enter invoice number, contract, valid dates and positive invoice total." });
            if (await db.RentalInvoices.AnyAsync(x => x.InvoiceNumber == input.InvoiceNumber.Trim(), ct))
                return Results.Conflict(new { message = "Invoice number already exists." });
            if (!await db.RentalContracts.AnyAsync(x => x.Id == input.ContractId, ct))
                return Results.BadRequest(new { message = "Contract not found." });
            if (input.RentChargeId is not null && !await db.RentCharges.AnyAsync(x =>
                x.Id == input.RentChargeId && x.ContractId == input.ContractId, ct))
                return Results.BadRequest(new { message = "The selected charge does not belong to this contract." });
            var invoice = new RentalInvoice { InvoiceNumber = input.InvoiceNumber.Trim(),
                ContractId = input.ContractId, RentChargeId = input.RentChargeId, InvoiceDate = input.InvoiceDate,
                DueDate = input.DueDate, Subtotal = input.Subtotal, TaxAmount = input.TaxAmount,
                TotalAmount = input.Subtotal + input.TaxAmount, Status = "Issued" };
            db.RentalInvoices.Add(invoice);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/rental/invoices/{invoice.Id}",
                new { invoice.Id, invoice.InvoiceNumber, invoice.TotalAmount, invoice.Status });
        }).RequireAuthorization(p => p.RequireRole("Administrator", "Manager"));

        group.MapPatch("/invoices/{id:guid}/void", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var invoice = await db.RentalInvoices.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (invoice is null) return Results.NotFound();
            if (invoice.Status != "Issued")
                return Results.Conflict(new { message = "Only an issued invoice can be voided." });
            invoice.Status = "Void";
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { invoice.Id, invoice.InvoiceNumber, invoice.Status });
        }).RequireAuthorization(p => p.RequireRole("Administrator", "Manager"));

        return app;
    }
}

public sealed record ContractInput(string ContractNumber, Guid UnitId, Guid LesseeId, DateOnly StartDate,
    DateOnly EndDate, decimal MonthlyRent, decimal SecurityDeposit, int RentDueDay, string? Terms);
public sealed record ContractDto(Guid Id, string ContractNumber, Guid UnitId, string BuildingName,
    string UnitCode, Guid LesseeId, string LesseeName, DateOnly StartDate, DateOnly EndDate,
    decimal MonthlyRent, decimal SecurityDeposit, int RentDueDay, string Status);
public sealed record ChargeInput(Guid ContractId, string ChargeNumber, DateOnly ChargeDate,
    DateOnly DueDate, string Description, decimal Amount);
public sealed record ChargeDto(Guid Id, string ChargeNumber, Guid ContractId, string ContractNumber,
    DateOnly ChargeDate, DateOnly DueDate, string Description, decimal Amount, decimal PaidAmount,
    decimal Balance, string Status);
public sealed record ReceiptInput(Guid ContractId, string ReceiptNumber, DateOnly ReceiptDate,
    decimal Amount, string PaymentMethod, string? ReferenceNumber, string? Notes);
public sealed record ReceiptDto(Guid Id, string ReceiptNumber, Guid ContractId, string ContractNumber,
    DateOnly ReceiptDate, decimal Amount, string PaymentMethod, string? ReferenceNumber);

public sealed record ContractStatusInput(string Status);\npublic sealed record MonthlyChargeGenerationInput(int Year, int Month);
public sealed record InvoiceInput(string InvoiceNumber, Guid ContractId, Guid? RentChargeId,
    DateOnly InvoiceDate, DateOnly DueDate, decimal Subtotal, decimal TaxAmount);
public sealed record InvoiceDto(Guid Id, string InvoiceNumber, Guid ContractId, string ContractNumber,
    Guid? RentChargeId, DateOnly InvoiceDate, DateOnly DueDate, decimal Subtotal,
    decimal TaxAmount, decimal TotalAmount, string Status);
