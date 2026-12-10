namespace RentManager.Api.Models;

/// <summary>Maintenance request and work order for a managed rental unit.</summary>
public sealed class MaintenanceOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public Guid UnitId { get; set; }
    public RentalUnit? Unit { get; set; }
    public Guid? ContractId { get; set; }
    public RentalContract? Contract { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "Normal";
    public string Status { get; set; } = "Open";
    public string? AssignedTo { get; set; }
    public decimal EstimatedCost { get; set; }
    public decimal ActualCost { get; set; }
    public DateOnly ReportedDate { get; set; }
    public DateOnly? CompletedDate { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
