namespace RentManager.Api.Models;

/// <summary>A building managed by the company for an owner.</summary>
public sealed class Building
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public Owner? Owner { get; set; }
    public string BuildingCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<RentalUnit> Units { get; set; } = new List<RentalUnit>();
}
