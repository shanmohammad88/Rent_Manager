using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RentManager.Api.Contracts;
using RentManager.Api.Data;
using RentManager.Api.Endpoints;
using RentManager.Api.Models;
using RentManager.Api.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("RentManager");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddDbContext<RentManagerDbContext>(options =>
        options.UseSqlServer(connectionString));

    builder.Services
        .AddIdentityCore<RentManagerUser>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequiredLength = 12;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddSignInManager()
        .AddEntityFrameworkStores<RentManagerDbContext>();
}

var signingKey = builder.Configuration["Jwt:SigningKey"];
var issuer = builder.Configuration["Jwt:Issuer"];
var audience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
{
    throw new InvalidOperationException(
        "Configure Jwt:SigningKey with a secret of at least 32 UTF-8 bytes using secure server configuration.");
}

if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException("Configure Jwt:Issuer and Jwt:Audience in server configuration.");
}

builder.Services.AddSingleton<TokenService>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

var app = builder.Build();

if (!string.IsNullOrWhiteSpace(connectionString))
{
    await DatabaseInitializer.InitializeAsync(app.Services, app.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (!string.IsNullOrWhiteSpace(connectionString))
{
    app.Use(async (context, next) =>
    {
        await next();
        if (context.Request.Path.StartsWithSegments("/api") &&
            !HttpMethods.IsGet(context.Request.Method) &&
            !HttpMethods.IsHead(context.Request.Method))
        {
            try
            {
                await using var scope = app.Services.CreateAsyncScope();
                var auditDb = scope.ServiceProvider.GetRequiredService<RentManagerDbContext>();
                var userIdValue = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                Guid? userId = Guid.TryParse(userIdValue, out var parsedUserId) ? parsedUserId : null;
                auditDb.AuditLogs.Add(new AuditLog
                {
                    UserId = userId,
                    UserEmail = context.User.FindFirstValue("email"),
                    HttpMethod = context.Request.Method,
                    RequestPath = context.Request.Path.Value ?? "/",
                    ResponseStatusCode = context.Response.StatusCode
                });
                await auditDb.SaveChangesAsync();
            }
            catch (Exception exception)
            {
                app.Logger.LogError(exception, "Unable to persist API audit event.");
            }
        }
    });
}

if (!string.IsNullOrWhiteSpace(connectionString))
{
    app.MapMasterDataEndpoints();
    app.MapRentalEndpoints();
    app.MapOperationsEndpoints();
}

app.MapGet("/health", async (IServiceProvider services, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        return Results.Json(new { status = "degraded", application = "RentManager.Api", database = "not-configured" },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    try
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentManagerDbContext>();
        var canConnect = await db.Database.CanConnectAsync(cancellationToken);

        return canConnect
            ? Results.Ok(new { status = "healthy", application = "RentManager.Api", database = "connected" })
            : Results.Json(new { status = "degraded", application = "RentManager.Api", database = "unavailable" },
                statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (Exception)
    {
        return Results.Json(new { status = "degraded", application = "RentManager.Api", database = "unavailable" },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}).WithName("HealthCheck");

if (!string.IsNullOrWhiteSpace(connectionString))
{
    app.MapPost("/api/auth/login", async (
        LoginRequest request,
        SignInManager<RentManagerUser> signInManager,
        UserManager<RentManagerUser> userManager,
        TokenService tokenService) =>
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Results.BadRequest(new { message = "Email and password are required." });
        }

        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || user.LockoutEnd > DateTimeOffset.UtcNow)
        {
            return Results.Json(new { message = "Invalid email or password, or account temporarily locked." },
                statusCode: StatusCodes.Status401Unauthorized);
        }

        var signInResult = await signInManager.CheckPasswordSignInAsync(
            user, request.Password, lockoutOnFailure: true);

        if (!signInResult.Succeeded)
        {
            return Results.Json(new { message = "Invalid email or password, or account temporarily locked." },
                statusCode: StatusCodes.Status401Unauthorized);
        }

        var (token, expiresAtUtc) = await tokenService.CreateAccessTokenAsync(user, userManager);
        var roles = await userManager.GetRolesAsync(user);

        return Results.Ok(new LoginResponse(
            token, expiresAtUtc, user.Email ?? string.Empty, user.DisplayName, roles.ToArray()));
    })
    .RequireRateLimiting("login")
    .WithName("Login");

    app.MapGet("/api/auth/me", (ClaimsPrincipal principal) =>
    {
        var roles = principal.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray();
        return Results.Ok(new
        {
            userId = principal.FindFirstValue(ClaimTypes.NameIdentifier),
            email = principal.FindFirstValue("email"),
            displayName = principal.FindFirstValue(ClaimTypes.Name),
            roles
        });
    })
    .RequireAuthorization()
    .WithName("CurrentUser");
}
else
{
    app.MapPost("/api/auth/login", () => Results.Json(
        new { message = "Authentication is unavailable until the SQL Server connection is configured." },
        statusCode: StatusCodes.Status503ServiceUnavailable));
}

app.Run();
