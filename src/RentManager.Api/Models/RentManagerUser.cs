using Microsoft.AspNetCore.Identity;

namespace RentManager.Api.Models;

public sealed class RentManagerUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
}
