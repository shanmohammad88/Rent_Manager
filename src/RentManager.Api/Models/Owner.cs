namespace RentManager.Api.Models;

/// <summary>A property owner recorded by the single managing company.</summary>
public sealed class Owner
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OwnerCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? NationalIdOrReference { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<Building> Buildings { get; set; } = new List<Building>();
}
