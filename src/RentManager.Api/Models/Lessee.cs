namespace RentManager.Api.Models;

/// <summary>A tenant/lessee registered with the managing company.</summary>
public sealed class Lessee
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string LesseeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? AlternatePhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? NationalIdOrReference { get; set; }
    public string? Address { get; set; }
    public string? EmergencyContact { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
