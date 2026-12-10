using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentManager.Api.Models;

namespace RentManager.Api.Data;

/// <summary>
/// The central SQL Server database context, including ASP.NET Core Identity tables.
/// </summary>
public sealed class RentManagerDbContext(
    DbContextOptions<RentManagerDbContext> options)
    : IdentityDbContext<RentManagerUser, IdentityRole<Guid>, Guid>(options)
{
}
