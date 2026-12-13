using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using RiedaLT.Api.Data;
using RiedaLT.Api.Models;
using RiedaLT.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RiedaLtContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("RiedaLT")
        ?? throw new InvalidOperationException(
            "Database connection string is missing."
        )
    )
);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IAdminUsersService, AdminUsersService>();
builder.Services.AddScoped<PriceCalculationService>();
builder.Services.AddScoped<ICarManagementService, CarManagementService>();
builder.Services.AddScoped<IDiscountCodeService, DiscountCodeService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<NewsletterService>();
builder.Services.AddScoped<ReportCalculationService>();
builder.Services.AddScoped<ReportGenerationService>();
builder.Services.AddScoped<ReportViewService>();

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme
    )
    .AddCookie(options =>
    {
        options.Cookie.Name = "RiedaLT.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.Cookie.SecurePolicy =
            CookieSecurePolicy.SameAsRequest;

        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = 401;
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = 403;
            return Task.CompletedTask;
        };

        options.Events.OnValidatePrincipal = async context =>
        {
            var principal = context.Principal;
            var role = principal?.FindFirstValue(ClaimTypes.Role);

            if (!int.TryParse(
                    principal?.FindFirstValue(ClaimTypes.NameIdentifier),
                    out var userId))
            {
                await RejectSessionAsync(context);
                return;
            }

            var db = context.HttpContext.RequestServices
                .GetRequiredService<RiedaLtContext>();
            var cancellationToken = context.HttpContext.RequestAborted;

            if (role == "customer")
            {
                // A removed customer account ends its login session.
                var customerActive = await db.Set<Klientas>()
                    .AsNoTracking()
                    .AnyAsync(
                        customer =>
                            customer.IdKlientas == userId &&
                            customer.SlaptažodžioMaiša != null &&
                            !customer.ElPaštas.EndsWith(
                                AccountService.DeletedEmailDomain),
                        cancellationToken);

                if (!customerActive)
                    await RejectSessionAsync(context);

                return;
            }

            if (role is not ("admin" or "employee"))
            {
                await RejectSessionAsync(context);
                return;
            }

            var positionName = await db.Set<Darbuotojas>()
                .AsNoTracking()
                .Where(employee =>
                    employee.IdDarbuotojas == userId &&
                    employee.SlaptažodžioMaiša != null &&
                    !employee.Elpaštas.EndsWith(
                        AccountService.DeletedEmailDomain))
                .Select(employee => employee.PareigosNavigation.Name)
                .SingleOrDefaultAsync(cancellationToken);

            var currentRole = positionName is null
                ? null
                : positionName.Equals(
                    "Administratorius",
                    StringComparison.OrdinalIgnoreCase)
                    ? "admin"
                    : "employee";

            if (currentRole != role)
                await RejectSessionAsync(context);
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

var webRootPath = app.Environment.WebRootPath ??
    Path.Combine(app.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(Path.Combine(webRootPath, "car-images"));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseCors("FrontendPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/api/db-test/data",
    async (RiedaLtContext db) =>
{
    var data = await db.Database
        .SqlQueryRaw<string>(
            "SELECT name AS Value FROM `rezervacijos_būsena`"
        )
        .ToListAsync();

    return Results.Ok(data);
});

if (app.Environment.IsDevelopment() &&
    args.Contains("--seed-demo"))
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<RiedaLtContext>();

    await DbSeeder.SeedAsync(db);
}

app.Run();

static async Task RejectSessionAsync(CookieValidatePrincipalContext context)
{
    context.RejectPrincipal();
    await context.HttpContext.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);
}