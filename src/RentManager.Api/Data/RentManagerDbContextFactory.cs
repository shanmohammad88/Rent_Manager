using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RentManager.Api.Data;

/// <summary>
/// Allows dotnet-ef to create the context without starting the API host.
/// Set ConnectionStrings__RentManager before running EF commands.
/// </summary>
public sealed class RentManagerDbContextFactory : IDesignTimeDbContextFactory<RentManagerDbContext>
{
    public RentManagerDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__RentManager");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set ConnectionStrings__RentManager before running dotnet ef migrations commands.");
        }

        var options = new DbContextOptionsBuilder<RentManagerDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new RentManagerDbContext(options);
    }
}
