namespace RentManager.Api.Models;

/// <summary>Amount of a receipt applied to a specific rent charge.</summary>
public sealed class ReceiptAllocation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReceiptId { get; set; }
    public RentReceipt? Receipt { get; set; }
    public Guid RentChargeId { get; set; }
    public RentCharge? RentCharge { get; set; }
    public decimal Amount { get; set; }
}
