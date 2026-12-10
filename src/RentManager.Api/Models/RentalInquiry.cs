namespace RentManager.Api.Models;

public sealed class RentalInquiry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string InquiryNumber { get; set; } = string.Empty;
    public string ProspectName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public Guid? UnitId { get; set; }
    public RentalUnit? Unit { get; set; }
    public DateOnly InquiryDate { get; set; }
    public string Source { get; set; } = "Walk-in";
    public string Status { get; set; } = "New";
    public DateOnly? FollowUpDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
