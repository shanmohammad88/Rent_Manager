using Microsoft.EntityFrameworkCore;
using RentManager.Api.Data;
using RentManager.Api.Models;

namespace RentManager.Api.Endpoints;

public static class OperationsEndpoints
{
    public static IEndpointRouteBuilder MapOperationsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/operations").RequireAuthorization();
        var managers = new[] { "Administrator", "Manager" };

        group.MapGet("/utilities", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.UtilityReadings.AsNoTracking().Include(x => x.Unit)
                .OrderByDescending(x => x.ReadingDate)
                .Select(x => new { x.Id, x.UnitId, unitCode = x.Unit!.UnitCode, x.UtilityType,
                    x.ReadingDate, x.PreviousReading, x.CurrentReading, unitsConsumed = x.CurrentReading - x.PreviousReading,
                    x.RatePerUnit, x.Amount, x.Notes }).ToListAsync(ct)));

        group.MapPost("/utilities", async (UtilityInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (input.UnitId == Guid.Empty || string.IsNullOrWhiteSpace(input.UtilityType) ||
                input.PreviousReading < 0 || input.CurrentReading < input.PreviousReading || input.RatePerUnit < 0)
                return Results.BadRequest(new { message = "Enter a unit, utility type, valid meter readings and a non-negative rate." });
            if (!await db.RentalUnits.AnyAsync(x => x.Id == input.UnitId && x.IsActive, ct))
                return Results.BadRequest(new { message = "The selected unit is not active." });
            var prior = await db.UtilityReadings.Where(x => x.UnitId == input.UnitId &&
                x.UtilityType == input.UtilityType.Trim()).OrderByDescending(x => x.ReadingDate)
                .ThenByDescending(x => x.CreatedAtUtc).FirstOrDefaultAsync(ct);
            if (prior is not null && (input.ReadingDate <= prior.ReadingDate || input.PreviousReading != prior.CurrentReading))
                return Results.Conflict(new { message = "Reading date must be later than the previous reading and previous reading must match the last recorded meter value." });
            var reading = new UtilityReading { UnitId = input.UnitId, UtilityType = input.UtilityType.Trim(),
                ReadingDate = input.ReadingDate, PreviousReading = input.PreviousReading,
                CurrentReading = input.CurrentReading, RatePerUnit = input.RatePerUnit,
                Amount = decimal.Round((input.CurrentReading - input.PreviousReading) * input.RatePerUnit, 2),
                Notes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim() };
            db.UtilityReadings.Add(reading);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/operations/utilities/{reading.Id}", new { reading.Id, reading.Amount });
        }).RequireAuthorization(p => p.RequireRole(managers));

        group.MapGet("/maintenance", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.MaintenanceOrders.AsNoTracking().Include(x => x.Unit)
                .OrderByDescending(x => x.ReportedDate).Select(x => new { x.Id, x.OrderNumber,
                    x.UnitId, unitCode = x.Unit!.UnitCode, x.Title, x.Description, x.Priority,
                    x.Status, x.AssignedTo, x.EstimatedCost, x.ActualCost, x.ReportedDate, x.CompletedDate }).ToListAsync(ct)));

        group.MapPost("/maintenance", async (MaintenanceInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.OrderNumber) || string.IsNullOrWhiteSpace(input.Title) ||
                string.IsNullOrWhiteSpace(input.Description) || input.UnitId == Guid.Empty ||
                input.EstimatedCost < 0 || !new[] { "Low", "Normal", "High", "Urgent" }.Contains(input.Priority))
                return Results.BadRequest(new { message = "Provide an order number, unit, title, description, valid priority and non-negative estimate." });
            if (await db.MaintenanceOrders.AnyAsync(x => x.OrderNumber == input.OrderNumber.Trim(), ct))
                return Results.Conflict(new { message = "Maintenance order number already exists." });
            if (!await db.RentalUnits.AnyAsync(x => x.Id == input.UnitId, ct))
                return Results.BadRequest(new { message = "Unit not found." });
            var order = new MaintenanceOrder { OrderNumber = input.OrderNumber.Trim(), UnitId = input.UnitId,
                ContractId = input.ContractId, Title = input.Title.Trim(), Description = input.Description.Trim(),
                Priority = input.Priority, AssignedTo = input.AssignedTo?.Trim(),
                EstimatedCost = input.EstimatedCost, ReportedDate = input.ReportedDate, Status = "Open" };
            db.MaintenanceOrders.Add(order);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/operations/maintenance/{order.Id}", new { order.Id, order.OrderNumber, order.Status });
        }).RequireAuthorization(p => p.RequireRole(managers));

        group.MapPatch("/maintenance/{id:guid}/status", async (Guid id, MaintenanceStatusInput input,
            RentManagerDbContext db, CancellationToken ct) =>
        {
            var allowed = new[] { "Open", "InProgress", "OnHold", "Completed", "Cancelled" };
            if (!allowed.Contains(input.Status))
                return Results.BadRequest(new { message = "Status must be Open, InProgress, OnHold, Completed or Cancelled." });
            var order = await db.MaintenanceOrders.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (order is null) return Results.NotFound();
            if (order.Status == "Completed" || order.Status == "Cancelled")
                return Results.Conflict(new { message = "A completed or cancelled order cannot be reopened through this action." });
            if (input.ActualCost < 0) return Results.BadRequest(new { message = "Actual cost cannot be negative." });
            order.Status = input.Status;
            if (input.ActualCost is not null) order.ActualCost = input.ActualCost.Value;
            order.AssignedTo = input.AssignedTo?.Trim() ?? order.AssignedTo;
            order.CompletedDate = input.Status == "Completed" ? input.CompletedDate ?? DateOnly.FromDateTime(DateTime.UtcNow) : null;
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { order.Id, order.Status, order.ActualCost, order.CompletedDate });
        }).RequireAuthorization(p => p.RequireRole(managers));

        group.MapGet("/expenses", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.Expenses.AsNoTracking().Include(x => x.Unit).OrderByDescending(x => x.ExpenseDate)
                .Select(x => new { x.Id, x.ExpenseNumber, x.Category, x.Description, x.Vendor,
                    x.UnitId, unitCode = x.Unit == null ? null : x.Unit.UnitCode, x.ExpenseDate,
                    x.Amount, x.PaymentMethod, x.ReferenceNumber }).ToListAsync(ct)));

        group.MapPost("/expenses", async (ExpenseInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.ExpenseNumber) || string.IsNullOrWhiteSpace(input.Category) ||
                string.IsNullOrWhiteSpace(input.Description) || input.Amount <= 0 ||
                string.IsNullOrWhiteSpace(input.PaymentMethod))
                return Results.BadRequest(new { message = "Enter an expense number, category, description, positive amount and payment method." });
            if (await db.Expenses.AnyAsync(x => x.ExpenseNumber == input.ExpenseNumber.Trim(), ct))
                return Results.Conflict(new { message = "Expense number already exists." });
            if (input.UnitId is not null && !await db.RentalUnits.AnyAsync(x => x.Id == input.UnitId, ct))
                return Results.BadRequest(new { message = "Unit not found." });
            var expense = new Expense { ExpenseNumber = input.ExpenseNumber.Trim(), Category = input.Category.Trim(),
                Description = input.Description.Trim(), Vendor = input.Vendor?.Trim(), UnitId = input.UnitId,
                ExpenseDate = input.ExpenseDate, Amount = input.Amount, PaymentMethod = input.PaymentMethod.Trim(),
                ReferenceNumber = input.ReferenceNumber?.Trim() };
            db.Expenses.Add(expense);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/operations/expenses/{expense.Id}", new { expense.Id, expense.ExpenseNumber, expense.Amount });
        }).RequireAuthorization(p => p.RequireRole(managers));

        group.MapGet("/inquiries", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.RentalInquiries.AsNoTracking().Include(x => x.Unit)
                .OrderByDescending(x => x.InquiryDate).Select(x => new { x.Id, x.InquiryNumber,
                    x.ProspectName, x.PhoneNumber, x.Email, x.UnitId,
                    unitCode = x.Unit == null ? null : x.Unit.UnitCode, x.InquiryDate, x.Source,
                    x.Status, x.FollowUpDate, x.Notes }).ToListAsync(ct)));

        group.MapPost("/inquiries", async (InquiryInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.InquiryNumber) || string.IsNullOrWhiteSpace(input.ProspectName))
                return Results.BadRequest(new { message = "Inquiry number and prospect name are required." });
            if (await db.RentalInquiries.AnyAsync(x => x.InquiryNumber == input.InquiryNumber.Trim(), ct))
                return Results.Conflict(new { message = "Inquiry number already exists." });
            if (input.UnitId is not null && !await db.RentalUnits.AnyAsync(x => x.Id == input.UnitId, ct))
                return Results.BadRequest(new { message = "Unit not found." });
            var inquiry = new RentalInquiry { InquiryNumber = input.InquiryNumber.Trim(),
                ProspectName = input.ProspectName.Trim(), PhoneNumber = input.PhoneNumber?.Trim(),
                Email = input.Email?.Trim(), UnitId = input.UnitId, InquiryDate = input.InquiryDate,
                Source = string.IsNullOrWhiteSpace(input.Source) ? "Walk-in" : input.Source.Trim(),
                FollowUpDate = input.FollowUpDate, Notes = input.Notes?.Trim(), Status = "New" };
            db.RentalInquiries.Add(inquiry);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/operations/inquiries/{inquiry.Id}", new { inquiry.Id, inquiry.InquiryNumber, inquiry.Status });
        }).RequireAuthorization(p => p.RequireRole(managers));

        group.MapPatch("/inquiries/{id:guid}/status", async (Guid id, InquiryStatusInput input,
            RentManagerDbContext db, CancellationToken ct) =>
        {
            var allowed = new[] { "New", "Contacted", "ViewingScheduled", "Negotiating", "Converted", "Lost" };
            if (!allowed.Contains(input.Status)) return Results.BadRequest(new { message = "Invalid inquiry status." });
            var inquiry = await db.RentalInquiries.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (inquiry is null) return Results.NotFound();
            inquiry.Status = input.Status;
            inquiry.FollowUpDate = input.FollowUpDate;
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { inquiry.Id, inquiry.Status, inquiry.FollowUpDate });
        }).RequireAuthorization(p => p.RequireRole(managers));

        group.MapGet("/reports/collection", async (DateOnly from, DateOnly to,
            RentManagerDbContext db, CancellationToken ct) =>
        {
            if (to < from) return Results.BadRequest(new { message = "End date must not be before start date." });
            var rows = await db.RentReceipts.AsNoTracking().Where(x => x.ReceiptDate >= from && x.ReceiptDate <= to)
                .GroupBy(x => x.ReceiptDate).Select(g => new { date = g.Key, total = g.Sum(x => x.Amount), receipts = g.Count() })
                .OrderBy(x => x.date).ToListAsync(ct);
            return Results.Ok(new { from, to, totalCollected = rows.Sum(x => x.total), daily = rows });
        });

        group.MapGet("/reports/outstanding", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.RentCharges.AsNoTracking().Where(x => x.Amount > x.PaidAmount)
                .Include(x => x.Contract).ThenInclude(x => x!.Lessee)
                .Select(x => new { x.Id, x.ChargeNumber, x.ContractId, contractNumber = x.Contract!.ContractNumber,
                    lessee = x.Contract.Lessee!.FullName, x.DueDate, x.Amount, x.PaidAmount,
                    balance = x.Amount - x.PaidAmount }).OrderBy(x => x.DueDate).ToListAsync(ct)));

        group.MapGet("/reports/expenses", async (DateOnly from, DateOnly to,
            RentManagerDbContext db, CancellationToken ct) =>
        {
            if (to < from) return Results.BadRequest(new { message = "End date must not be before start date." });
            var rows = await db.Expenses.AsNoTracking().Where(x => x.ExpenseDate >= from && x.ExpenseDate <= to)
                .GroupBy(x => x.Category).Select(g => new { category = g.Key, total = g.Sum(x => x.Amount), count = g.Count() })
                .OrderBy(x => x.category).ToListAsync(ct);
            return Results.Ok(new { from, to, totalExpenses = rows.Sum(x => x.total), categories = rows });
        });

        group.MapGet("/reports/occupancy", async (RentManagerDbContext db, CancellationToken ct) =>
        {
            var total = await db.RentalUnits.CountAsync(x => x.IsActive, ct);
            var occupied = await db.RentalContracts.CountAsync(x => x.Status == "Active" &&
                x.StartDate <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndDate >= DateOnly.FromDateTime(DateTime.UtcNow), ct);
            return Results.Ok(new { activeUnits = total, occupiedUnits = occupied,
                vacantUnits = Math.Max(0, total - occupied), occupancyPercent = total == 0 ? 0m : decimal.Round(occupied * 100m / total, 2) });
        });

        group.MapGet("/audit-logs", async (int? take, RentManagerDbContext db, CancellationToken ct) =>
        {
            var limit = Math.Clamp(take ?? 100, 1, 500);
            return Results.Ok(await db.AuditLogs.AsNoTracking()
                .OrderByDescending(x => x.OccurredAtUtc).Take(limit)
                .Select(x => new { x.Id, x.UserId, x.UserEmail, x.HttpMethod,
                    x.RequestPath, x.ResponseStatusCode, x.OccurredAtUtc }).ToListAsync(ct));
        }).RequireAuthorization(p => p.RequireRole("Administrator"));

        return app;
    }
}

public sealed record UtilityInput(Guid UnitId, string UtilityType, DateOnly ReadingDate,
    decimal PreviousReading, decimal CurrentReading, decimal RatePerUnit, string? Notes);
public sealed record MaintenanceInput(string OrderNumber, Guid UnitId, Guid? ContractId,
    string Title, string Description, string Priority, string? AssignedTo,
    decimal EstimatedCost, DateOnly ReportedDate);
public sealed record MaintenanceStatusInput(string Status, decimal? ActualCost, string? AssignedTo, DateOnly? CompletedDate);
public sealed record ExpenseInput(string ExpenseNumber, string Category, string Description,
    string? Vendor, Guid? UnitId, DateOnly ExpenseDate, decimal Amount, string PaymentMethod, string? ReferenceNumber);
public sealed record InquiryInput(string InquiryNumber, string ProspectName, string? PhoneNumber,
    string? Email, Guid? UnitId, DateOnly InquiryDate, string? Source, DateOnly? FollowUpDate, string? Notes);
public sealed record InquiryStatusInput(string Status, DateOnly? FollowUpDate);
