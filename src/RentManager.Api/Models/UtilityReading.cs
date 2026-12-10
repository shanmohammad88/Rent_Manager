namespace RentManager.Api.Models;

/// <summary>Water or electricity meter reading associated with a rental unit.</summary>
public sealed class UtilityReading
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UnitId { get; set; }
    public RentalUnit? Unit { get; set; }
    public string UtilityType { get; set; } = "Electricity";
    public DateOnly ReadingDate { get; set; }
    public decimal PreviousReading { get; set; }
    public decimal CurrentReading { get; set; }
    public decimal RatePerUnit { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
