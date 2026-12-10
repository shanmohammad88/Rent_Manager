namespace RentManager.Api.Models;

/// <summary>Rent or other recurring charge posted to a rental contract.</summary>
public sealed class RentCharge
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ContractId { get; set; }
    public RentalContract? Contract { get; set; }
    public string ChargeNumber { get; set; } = string.Empty;\n    public string? BillingPeriod { get; set; }
    public DateOnly ChargeDate { get; set; }
    public DateOnly DueDate { get; set; }
    public string Description { get; set; } = "Monthly rent";
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public string Status { get; set; } = "Unpaid";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
