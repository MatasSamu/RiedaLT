using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<RiedaLtContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("RiedaLT")
        ?? throw new InvalidOperationException(
            "Database connection string is missing.")));

// Kontrolerių registravimas
builder.Services.AddControllers();

// API dokumentacija
builder.Services.AddOpenApi();

// Frontend prieigos konfigūracija
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// API dokumentacija kūrimo aplinkoje
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS naudojamas ne kūrimo aplinkoje
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("FrontendPolicy");

app.UseAuthorization();

app.MapControllers();

app.MapGet("/api/db-test/data", async (RiedaLtContext db) =>
{
    var data = await db.Database
        .SqlQueryRaw<string>(
            "SELECT name AS Value FROM `rezervacijos_būsena`")
        .ToListAsync();

    return Results.Ok(data);
});

app.Run();