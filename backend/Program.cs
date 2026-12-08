using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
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
builder.Services.AddScoped<PriceCalculationService>();
builder.Services.AddScoped<ICarManagementService, CarManagementService>();
builder.Services.AddScoped<IDiscountCodeService, DiscountCodeService>();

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