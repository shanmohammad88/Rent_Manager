namespace RentManager.Api.Models;

/// <summary>Operational case or data issue raised for follow-up.</summary>
public sealed class DataIssue
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string IssueNumber { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "Normal";
    public string Status { get; set; } = "Open";
    public string? AssignedTo { get; set; }
    public DateOnly OpenedDate { get; set; }
    public DateOnly? ClosedDate { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
