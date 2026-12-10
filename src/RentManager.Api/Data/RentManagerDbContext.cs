using Microsoft.EntityFrameworkCore;

namespace RentManager.Api.Data;

/// <summary>
/// Central database context. Domain entities and migrations are added in the
/// database-foundation implementation step.
/// </summary>
public sealed class RentManagerDbContext(DbContextOptions<RentManagerDbContext> options)
    : DbContext(options)
{
}
