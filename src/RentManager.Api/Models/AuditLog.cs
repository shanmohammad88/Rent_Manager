namespace RentManager.Api.Models;

public sealed class AuditLog
{
    public long Id { get; set; }
    public Guid? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string HttpMethod { get; set; } = string.Empty;
    public string RequestPath { get; set; } = string.Empty;
    public int ResponseStatusCode { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}
