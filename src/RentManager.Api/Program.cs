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

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    application = "RentManager.Api"
})).WithName("HealthCheck");

app.Run();
