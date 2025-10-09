// bodega-service/Program.cs
using Microsoft.EntityFrameworkCore;
using Shared.Data;
using bodega_service.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Configurar Entity Framework con MySQL
builder.Services.AddDbContext<SupermercadoContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")!));

// Registrar servicios
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IBodegaService, BodegaService>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();

// Agregar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Bodega Service API", 
        Version = "v1",
        Description = "API para gestión de productos, bodegas y movimientos de stock del supermercado",
        Contact = new() 
        {
            Name = "Supermercado - Bodega Service",
            Email = "support@supermercado.com"
        }
    });
    
    // Configurar esquemas para mejor documentación
    c.DescribeAllParametersInCamelCase();
    
    // Agrupar por tags
    c.TagActionsBy(api => new[] { api.GroupName ?? api.ActionDescriptor.RouteValues["controller"] });
    c.DocInclusionPredicate((name, api) => true);
});

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configurar logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configurar pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bodega Service API v1");
        c.RoutePrefix = string.Empty; // Swagger en la raíz
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Endpoint de prueba de conexión
app.MapGet("/test-connection", async (SupermercadoContext context) =>
{
    try
    {
        await context.Database.CanConnectAsync();
        return Results.Ok(new { message = "Conexión exitosa", timestamp = DateTime.Now, service = "bodega-service" });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error: {ex.Message}");
    }
});

// Endpoint de health check
app.MapGet("/health", () => Results.Ok(new { 
    status = "healthy", 
    service = "bodega-service",
    timestamp = DateTime.Now 
}));

app.Run();