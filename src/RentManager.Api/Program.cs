using Microsoft.EntityFrameworkCore;
using RentManager.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("RentManager");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddDbContext<RentManagerDbContext>(options =>
        options.UseSqlServer(connectionString));
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/health", async (IServiceProvider services, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        return Results.Json(new
        {
            status = "degraded",
            application = "RentManager.Api",
            database = "not-configured",
            message = "The API is running, but the RentManager SQL Server connection is not configured."
        }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    try
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentManagerDbContext>();
        var canConnect = await db.Database.CanConnectAsync(cancellationToken);

        return canConnect
            ? Results.Ok(new
            {
                status = "healthy",
                application = "RentManager.Api",
                database = "connected"
            })
            : Results.Json(new
            {
                status = "degraded",
                application = "RentManager.Api",
                database = "unavailable",
                message = "SQL Server could not be reached."
            }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (Exception)
    {
        return Results.Json(new
        {
            status = "degraded",
            application = "RentManager.Api",
            database = "unavailable",
            message = "The database connection failed. Check the server configuration and SQL Server service."
        }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}).WithName("HealthCheck");

app.Run();
