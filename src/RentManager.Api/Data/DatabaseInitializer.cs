using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RentManager.Api.Models;

namespace RentManager.Api.Data;

public static class DatabaseInitializer
{
    private static readonly string[] Roles = ["Administrator", "Manager", "Staff"];

    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentManagerDbContext>();
        if (!db.Database.GetMigrations().Any())
        {
            throw new InvalidOperationException(
                "No EF Core migrations were found. Create the InitialIdentitySchema migration before starting the API.");
        }

        var pendingMigrations = await db.Database.GetPendingMigrationsAsync(cancellationToken);
        if (pendingMigrations.Any())
        {
            throw new InvalidOperationException(
                "Database migrations are pending. Run 'dotnet ef database update' before starting the API.");
        }

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var roleName in Roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create role '{roleName}': {string.Join("; ", roleResult.Errors.Select(x => x.Description))}");
                }
            }
        }

        var email = configuration["BootstrapAdmin:Email"]?.Trim();
        var password = configuration["BootstrapAdmin:Password"];
        var displayName = configuration["BootstrapAdmin:DisplayName"]?.Trim();

        var hasAnyBootstrapValue = !string.IsNullOrWhiteSpace(email)
            || !string.IsNullOrWhiteSpace(password)
            || !string.IsNullOrWhiteSpace(displayName);

        if (!hasAnyBootstrapValue)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password)
            || string.IsNullOrWhiteSpace(displayName))
        {
            throw new InvalidOperationException(
                "Set all three BootstrapAdmin values (Email, Password and DisplayName), or leave all three empty.");
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<RentManagerUser>>();
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new RentManagerUser
            {
                UserName = email,
                Email = email,
                DisplayName = displayName,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create the initial administrator: {string.Join("; ", createResult.Errors.Select(x => x.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, "Administrator"))
        {
            var roleResult = await userManager.AddToRoleAsync(user, "Administrator");
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not assign Administrator role: {string.Join("; ", roleResult.Errors.Select(x => x.Description))}");
            }
        }
    }
}
