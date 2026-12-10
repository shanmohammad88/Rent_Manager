using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentManager.Api.Data;
using RentManager.Api.Models;

namespace RentManager.Api.Endpoints;

public static class MasterDataEndpoints
{
    public static IEndpointRouteBuilder MapMasterDataEndpoints(this IEndpointRouteBuilder app)
    {
        var owners = app.MapGroup("/api/owners").RequireAuthorization();
        owners.MapGet("/", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.Owners.AsNoTracking().OrderBy(x => x.FullName).Select(x => new OwnerDto(
                x.Id, x.OwnerCode, x.FullName, x.PhoneNumber, x.Email, x.NationalIdOrReference,
                x.Address, x.Notes, x.IsActive)).ToListAsync(ct)));
        owners.MapGet("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.Owners.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
            return x is null ? Results.NotFound() : Results.Ok(ToDto(x));
        });
        owners.MapPost("/", async (OwnerInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.OwnerCode) || string.IsNullOrWhiteSpace(input.FullName))
                return Results.BadRequest(new { message = "Owner code and full name are required." });
            var code = input.OwnerCode.Trim();
            if (await db.Owners.AnyAsync(x => x.OwnerCode == code, ct))
                return Results.Conflict(new { message = "Owner code already exists." });
            var x = new Owner { OwnerCode = code, FullName = input.FullName.Trim(),
                PhoneNumber = Clean(input.PhoneNumber), Email = Clean(input.Email),
                NationalIdOrReference = Clean(input.NationalIdOrReference), Address = Clean(input.Address),
                Notes = Clean(input.Notes), IsActive = input.IsActive };
            db.Owners.Add(x);
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/owners/{x.Id}", ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        owners.MapPut("/{id:guid}", async (Guid id, OwnerInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.OwnerCode) || string.IsNullOrWhiteSpace(input.FullName))
                return Results.BadRequest(new { message = "Owner code and full name are required." });
            var x = await db.Owners.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            var code = input.OwnerCode.Trim();
            if (await db.Owners.AnyAsync(x => x.Id != id && x.OwnerCode == code, ct))
                return Results.Conflict(new { message = "Owner code already exists." });
            x.OwnerCode = code; x.FullName = input.FullName.Trim(); x.PhoneNumber = Clean(input.PhoneNumber);
            x.Email = Clean(input.Email); x.NationalIdOrReference = Clean(input.NationalIdOrReference);
            x.Address = Clean(input.Address); x.Notes = Clean(input.Notes); x.IsActive = input.IsActive;
            await db.SaveChangesAsync(ct);
            return Results.Ok(ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        owners.MapDelete("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.Owners.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            x.IsActive = false;
            await db.SaveChangesAsync(ct);
            return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));

        var buildings = app.MapGroup("/api/buildings").RequireAuthorization();
        buildings.MapGet("/", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.Buildings.AsNoTracking().OrderBy(x => x.Name).Select(x => new BuildingDto(
                x.Id, x.OwnerId, x.Owner!.FullName, x.BuildingCode, x.Name, x.Address, x.City, x.Notes, x.IsActive)).ToListAsync(ct)));
        buildings.MapGet("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.Buildings.AsNoTracking().Include(x => x.Owner).FirstOrDefaultAsync(x => x.Id == id, ct);
            return x is null ? Results.NotFound() : Results.Ok(ToDto(x));
        });
        buildings.MapPost("/", async (BuildingInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (input.OwnerId == Guid.Empty || string.IsNullOrWhiteSpace(input.BuildingCode) || string.IsNullOrWhiteSpace(input.Name))
                return Results.BadRequest(new { message = "Owner, building code and building name are required." });
            if (!await db.Owners.AnyAsync(x => x.Id == input.OwnerId, ct))
                return Results.BadRequest(new { message = "Selected owner does not exist." });
            var code = input.BuildingCode.Trim();
            if (await db.Buildings.AnyAsync(x => x.OwnerId == input.OwnerId && x.BuildingCode == code, ct))
                return Results.Conflict(new { message = "This building code already exists for the selected owner." });
            var x = new Building { OwnerId = input.OwnerId, BuildingCode = code, Name = input.Name.Trim(),
                Address = Clean(input.Address), City = Clean(input.City), Notes = Clean(input.Notes), IsActive = input.IsActive };
            db.Buildings.Add(x); await db.SaveChangesAsync(ct);
            await db.Entry(x).Reference(x => x.Owner).LoadAsync(ct);
            return Results.Created($"/api/buildings/{x.Id}", ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        buildings.MapPut("/{id:guid}", async (Guid id, BuildingInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (input.OwnerId == Guid.Empty || string.IsNullOrWhiteSpace(input.BuildingCode) || string.IsNullOrWhiteSpace(input.Name))
                return Results.BadRequest(new { message = "Owner, building code and building name are required." });
            if (!await db.Owners.AnyAsync(x => x.Id == input.OwnerId, ct))
                return Results.BadRequest(new { message = "Selected owner does not exist." });
            var x = await db.Buildings.Include(x => x.Owner).FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            var code = input.BuildingCode.Trim();
            if (await db.Buildings.AnyAsync(x => x.Id != id && x.OwnerId == input.OwnerId && x.BuildingCode == code, ct))
                return Results.Conflict(new { message = "This building code already exists for the selected owner." });
            x.OwnerId = input.OwnerId; x.BuildingCode = code; x.Name = input.Name.Trim();
            x.Address = Clean(input.Address); x.City = Clean(input.City); x.Notes = Clean(input.Notes); x.IsActive = input.IsActive;
            await db.SaveChangesAsync(ct);
            await db.Entry(x).Reference(x => x.Owner).LoadAsync(ct);
            return Results.Ok(ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        buildings.MapDelete("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.Buildings.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            x.IsActive = false; await db.SaveChangesAsync(ct); return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));

        var units = app.MapGroup("/api/units").RequireAuthorization();
        units.MapGet("/", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.RentalUnits.AsNoTracking().OrderBy(x => x.UnitCode).Select(x => new UnitDto(
                x.Id, x.BuildingId, x.Building!.Name, x.UnitCode, x.Floor, x.UnitType,
                x.AreaSquareFeet, x.DefaultMonthlyRent, x.SecurityDeposit, x.Notes, x.IsActive)).ToListAsync(ct)));
        units.MapGet("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.RentalUnits.AsNoTracking().Include(x => x.Building).FirstOrDefaultAsync(x => x.Id == id, ct);
            return x is null ? Results.NotFound() : Results.Ok(ToDto(x));
        });
        units.MapPost("/", async (UnitInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (input.BuildingId == Guid.Empty || string.IsNullOrWhiteSpace(input.UnitCode) || input.DefaultMonthlyRent < 0 || input.SecurityDeposit < 0 || input.AreaSquareFeet < 0)
                return Results.BadRequest(new { message = "Building and unit code are required; area, rent and deposit cannot be negative." });
            if (!await db.Buildings.AnyAsync(x => x.Id == input.BuildingId, ct))
                return Results.BadRequest(new { message = "Selected building does not exist." });
            var code = input.UnitCode.Trim();
            if (await db.RentalUnits.AnyAsync(x => x.BuildingId == input.BuildingId && x.UnitCode == code, ct))
                return Results.Conflict(new { message = "Unit code already exists in this building." });
            var x = new RentalUnit { BuildingId = input.BuildingId, UnitCode = code, Floor = Clean(input.Floor),
                UnitType = Clean(input.UnitType), AreaSquareFeet = input.AreaSquareFeet, DefaultMonthlyRent = input.DefaultMonthlyRent,
                SecurityDeposit = input.SecurityDeposit, Notes = Clean(input.Notes), IsActive = input.IsActive };
            db.RentalUnits.Add(x); await db.SaveChangesAsync(ct);
            await db.Entry(x).Reference(x => x.Building).LoadAsync(ct);
            return Results.Created($"/api/units/{x.Id}", ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        units.MapPut("/{id:guid}", async (Guid id, UnitInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (input.BuildingId == Guid.Empty || string.IsNullOrWhiteSpace(input.UnitCode) || input.DefaultMonthlyRent < 0 || input.SecurityDeposit < 0 || input.AreaSquareFeet < 0)
                return Results.BadRequest(new { message = "Building and unit code are required; area, rent and deposit cannot be negative." });
            if (!await db.Buildings.AnyAsync(x => x.Id == input.BuildingId, ct))
                return Results.BadRequest(new { message = "Selected building does not exist." });
            var x = await db.RentalUnits.Include(x => x.Building).FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            var code = input.UnitCode.Trim();
            if (await db.RentalUnits.AnyAsync(x => x.Id != id && x.BuildingId == input.BuildingId && x.UnitCode == code, ct))
                return Results.Conflict(new { message = "Unit code already exists in this building." });
            x.BuildingId = input.BuildingId; x.UnitCode = code; x.Floor = Clean(input.Floor);
            x.UnitType = Clean(input.UnitType); x.AreaSquareFeet = input.AreaSquareFeet;
            x.DefaultMonthlyRent = input.DefaultMonthlyRent; x.SecurityDeposit = input.SecurityDeposit;
            x.Notes = Clean(input.Notes); x.IsActive = input.IsActive;
            await db.SaveChangesAsync(ct); await db.Entry(x).Reference(x => x.Building).LoadAsync(ct);
            return Results.Ok(ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        units.MapDelete("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.RentalUnits.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            x.IsActive = false; await db.SaveChangesAsync(ct); return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));

        var lessees = app.MapGroup("/api/lessees").RequireAuthorization();
        lessees.MapGet("/", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.Lessees.AsNoTracking().OrderBy(x => x.FullName).Select(x => new LesseeDto(
                x.Id, x.LesseeCode, x.FullName, x.PhoneNumber, x.AlternatePhoneNumber, x.Email,
                x.NationalIdOrReference, x.Address, x.EmergencyContact, x.Notes, x.IsActive)).ToListAsync(ct)));
        lessees.MapGet("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.Lessees.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
            return x is null ? Results.NotFound() : Results.Ok(ToDto(x));
        });
        lessees.MapPost("/", async (LesseeInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.LesseeCode) || string.IsNullOrWhiteSpace(input.FullName))
                return Results.BadRequest(new { message = "Lessee code and full name are required." });
            var code = input.LesseeCode.Trim();
            if (await db.Lessees.AnyAsync(x => x.LesseeCode == code, ct))
                return Results.Conflict(new { message = "Lessee code already exists." });
            var x = new Lessee { LesseeCode = code, FullName = input.FullName.Trim(), PhoneNumber = Clean(input.PhoneNumber),
                AlternatePhoneNumber = Clean(input.AlternatePhoneNumber), Email = Clean(input.Email),
                NationalIdOrReference = Clean(input.NationalIdOrReference), Address = Clean(input.Address),
                EmergencyContact = Clean(input.EmergencyContact), Notes = Clean(input.Notes), IsActive = input.IsActive };
            db.Lessees.Add(x); await db.SaveChangesAsync(ct); return Results.Created($"/api/lessees/{x.Id}", ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        lessees.MapPut("/{id:guid}", async (Guid id, LesseeInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.LesseeCode) || string.IsNullOrWhiteSpace(input.FullName))
                return Results.BadRequest(new { message = "Lessee code and full name are required." });
            var x = await db.Lessees.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            var code = input.LesseeCode.Trim();
            if (await db.Lessees.AnyAsync(x => x.Id != id && x.LesseeCode == code, ct))
                return Results.Conflict(new { message = "Lessee code already exists." });
            x.LesseeCode = code; x.FullName = input.FullName.Trim(); x.PhoneNumber = Clean(input.PhoneNumber);
            x.AlternatePhoneNumber = Clean(input.AlternatePhoneNumber); x.Email = Clean(input.Email);
            x.NationalIdOrReference = Clean(input.NationalIdOrReference); x.Address = Clean(input.Address);
            x.EmergencyContact = Clean(input.EmergencyContact); x.Notes = Clean(input.Notes); x.IsActive = input.IsActive;
            await db.SaveChangesAsync(ct); return Results.Ok(ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        lessees.MapDelete("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.Lessees.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            x.IsActive = false; await db.SaveChangesAsync(ct); return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));

        var accounts = app.MapGroup("/api/chart-of-accounts").RequireAuthorization();
        accounts.MapGet("/", async (RentManagerDbContext db, CancellationToken ct) =>
            Results.Ok(await db.ChartOfAccounts.AsNoTracking().OrderBy(x => x.AccountCode).Select(x => new AccountDto(
                x.Id, x.AccountCode, x.AccountName, x.AccountType, x.ParentAccountId, x.IsSystemAccount, x.IsActive)).ToListAsync(ct)));
        accounts.MapGet("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.ChartOfAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
            return x is null ? Results.NotFound() : Results.Ok(ToDto(x));
        });
        accounts.MapPost("/", async (AccountInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.AccountCode) || string.IsNullOrWhiteSpace(input.AccountName) || string.IsNullOrWhiteSpace(input.AccountType))
                return Results.BadRequest(new { message = "Account code, name and type are required." });
            var code = input.AccountCode.Trim();
            if (await db.ChartOfAccounts.AnyAsync(x => x.AccountCode == code, ct))
                return Results.Conflict(new { message = "Account code already exists." });
            if (input.ParentAccountId.HasValue && !await db.ChartOfAccounts.AnyAsync(x => x.Id == input.ParentAccountId, ct))
                return Results.BadRequest(new { message = "Parent account does not exist." });
            var x = new ChartOfAccount { AccountCode = code, AccountName = input.AccountName.Trim(),
                AccountType = input.AccountType.Trim(), ParentAccountId = input.ParentAccountId, IsActive = input.IsActive };
            db.ChartOfAccounts.Add(x); await db.SaveChangesAsync(ct); return Results.Created($"/api/chart-of-accounts/{x.Id}", ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        accounts.MapPut("/{id:guid}", async (Guid id, AccountInput input, RentManagerDbContext db, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(input.AccountCode) || string.IsNullOrWhiteSpace(input.AccountName) || string.IsNullOrWhiteSpace(input.AccountType))
                return Results.BadRequest(new { message = "Account code, name and type are required." });
            if (input.ParentAccountId == id) return Results.BadRequest(new { message = "An account cannot be its own parent." });
            if (input.ParentAccountId.HasValue && !await db.ChartOfAccounts.AnyAsync(x => x.Id == input.ParentAccountId, ct))
                return Results.BadRequest(new { message = "Parent account does not exist." });
            var x = await db.ChartOfAccounts.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            var code = input.AccountCode.Trim();
            if (await db.ChartOfAccounts.AnyAsync(x => x.Id != id && x.AccountCode == code, ct))
                return Results.Conflict(new { message = "Account code already exists." });
            x.AccountCode = code; x.AccountName = input.AccountName.Trim(); x.AccountType = input.AccountType.Trim();
            x.ParentAccountId = input.ParentAccountId; x.IsActive = input.IsActive;
            await db.SaveChangesAsync(ct); return Results.Ok(ToDto(x));
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));
        accounts.MapDelete("/{id:guid}", async (Guid id, RentManagerDbContext db, CancellationToken ct) =>
        {
            var x = await db.ChartOfAccounts.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (x is null) return Results.NotFound();
            if (x.IsSystemAccount) return Results.Conflict(new { message = "System accounts cannot be deactivated." });
            x.IsActive = false; await db.SaveChangesAsync(ct); return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole("Administrator", "Manager"));

        return app;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static OwnerDto ToDto(Owner x) => new(x.Id, x.OwnerCode, x.FullName, x.PhoneNumber, x.Email, x.NationalIdOrReference, x.Address, x.Notes, x.IsActive);
    private static BuildingDto ToDto(Building x) => new(x.Id, x.OwnerId, x.Owner?.FullName ?? string.Empty, x.BuildingCode, x.Name, x.Address, x.City, x.Notes, x.IsActive);
    private static UnitDto ToDto(RentalUnit x) => new(x.Id, x.BuildingId, x.Building?.Name ?? string.Empty, x.UnitCode, x.Floor, x.UnitType, x.AreaSquareFeet, x.DefaultMonthlyRent, x.SecurityDeposit, x.Notes, x.IsActive);
    private static LesseeDto ToDto(Lessee x) => new(x.Id, x.LesseeCode, x.FullName, x.PhoneNumber, x.AlternatePhoneNumber, x.Email, x.NationalIdOrReference, x.Address, x.EmergencyContact, x.Notes, x.IsActive);
    private static AccountDto ToDto(ChartOfAccount x) => new(x.Id, x.AccountCode, x.AccountName, x.AccountType, x.ParentAccountId, x.IsSystemAccount, x.IsActive);
}

public sealed record OwnerInput(string OwnerCode, string FullName, string? PhoneNumber, string? Email, string? NationalIdOrReference, string? Address, string? Notes, bool IsActive = true);
public sealed record OwnerDto(Guid Id, string OwnerCode, string FullName, string? PhoneNumber, string? Email, string? NationalIdOrReference, string? Address, string? Notes, bool IsActive);
public sealed record BuildingInput(Guid OwnerId, string BuildingCode, string Name, string? Address, string? City, string? Notes, bool IsActive = true);
public sealed record BuildingDto(Guid Id, Guid OwnerId, string OwnerName, string BuildingCode, string Name, string? Address, string? City, string? Notes, bool IsActive);
public sealed record UnitInput(Guid BuildingId, string UnitCode, string? Floor, string? UnitType, decimal? AreaSquareFeet, decimal DefaultMonthlyRent, decimal SecurityDeposit, string? Notes, bool IsActive = true);
public sealed record UnitDto(Guid Id, Guid BuildingId, string BuildingName, string UnitCode, string? Floor, string? UnitType, decimal? AreaSquareFeet, decimal DefaultMonthlyRent, decimal SecurityDeposit, string? Notes, bool IsActive);
public sealed record LesseeInput(string LesseeCode, string FullName, string? PhoneNumber, string? AlternatePhoneNumber, string? Email, string? NationalIdOrReference, string? Address, string? EmergencyContact, string? Notes, bool IsActive = true);
public sealed record LesseeDto(Guid Id, string LesseeCode, string FullName, string? PhoneNumber, string? AlternatePhoneNumber, string? Email, string? NationalIdOrReference, string? Address, string? EmergencyContact, string? Notes, bool IsActive);
public sealed record AccountInput(string AccountCode, string AccountName, string AccountType, Guid? ParentAccountId, bool IsActive = true);
public sealed record AccountDto(Guid Id, string AccountCode, string AccountName, string AccountType, Guid? ParentAccountId, bool IsSystemAccount, bool IsActive);
