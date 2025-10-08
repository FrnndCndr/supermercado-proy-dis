// bodega-service/Program.cs y ventas-service/Program.cs
using Microsoft.EntityFrameworkCore;
using Shared.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Configurar Entity Framework con MySQL
builder.Services.AddDbContext<SupermercadoContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")!));

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/test-connection", async (SupermercadoContext context) =>
{
    try
    {
        await context.Database.CanConnectAsync();
        return Results.Ok(new { message = "Conexión exitosa", timestamp = DateTime.Now });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error: {ex.Message}");
    }
});

app.Run();