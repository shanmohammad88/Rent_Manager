namespace RentManager.Api.Models;

/// <summary>Invoice issued for a contract charge or utility amount.</summary>
public sealed class RentalInvoice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public RentalContract? Contract { get; set; }
    public Guid? RentChargeId { get; set; }
    public RentCharge? RentCharge { get; set; }
    public DateOnly InvoiceDate { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Issued";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
