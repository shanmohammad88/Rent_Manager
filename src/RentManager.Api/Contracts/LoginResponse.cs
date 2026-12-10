namespace RentManager.Api.Contracts;

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string Email,
    string DisplayName,
    IReadOnlyList<string> Roles);
