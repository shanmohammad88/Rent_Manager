namespace RentManager.Api.Models;

public sealed class Expense
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ExpenseNumber { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Vendor { get; set; }
    public Guid? UnitId { get; set; }
    public RentalUnit? Unit { get; set; }
    public DateOnly ExpenseDate { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string? ReferenceNumber { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
