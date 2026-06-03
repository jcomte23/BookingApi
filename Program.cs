using Scalar.AspNetCore;
using BookingApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
// Configure Entity Framework Core with PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// Middleware para la Welcome Page
app.UseWelcomePage(new WelcomePageOptions
{
    Path = "/"
});

// GET: probar la conexion con la base de datos
app.MapGet("/api/test-db-connection", async (BookingDbContext db) =>
{
    try
    {
        bool canConnect = await db.Database.CanConnectAsync();

        if (!canConnect)
        {
            return Results.Problem("No se pudo conectar a la base de datos");
        }

        return Results.Ok("Conexión exitosa");
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.MapControllers();

app.Run();
