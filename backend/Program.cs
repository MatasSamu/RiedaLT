var builder = WebApplication.CreateBuilder(args);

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

app.Run();