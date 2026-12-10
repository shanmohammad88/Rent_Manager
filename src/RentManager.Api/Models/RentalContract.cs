namespace RentManager.Api.Models;

/// <summary>Agreement connecting one lessee to one rentable unit for a defined term.</summary>
public sealed class RentalContract
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ContractNumber { get; set; } = string.Empty;
    public Guid UnitId { get; set; }
    public RentalUnit? Unit { get; set; }
    public Guid LesseeId { get; set; }
    public Lessee? Lessee { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal SecurityDeposit { get; set; }
    public int RentDueDay { get; set; } = 1;
    public string Status { get; set; } = "Draft";
    public string? Terms { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<RentCharge> Charges { get; set; } = new List<RentCharge>();
}
