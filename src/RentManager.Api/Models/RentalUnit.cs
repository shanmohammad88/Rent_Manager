namespace RentManager.Api.Models;

/// <summary>An individually rentable unit within a building.</summary>
public sealed class RentalUnit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BuildingId { get; set; }
    public Building? Building { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public string? Floor { get; set; }
    public string? UnitType { get; set; }
    public decimal? AreaSquareFeet { get; set; }
    public decimal DefaultMonthlyRent { get; set; }
    public decimal SecurityDeposit { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
