using GestorInstrumentos.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURACIÓN DE SERVICIOS ---

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configuración de Swagger "Fresita"
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Sistema de Gestión de Instrumentos ITLA",
        Version = "v1.0",
        Description = "API y Aplicación Web para administración de instrumentos musicales.",
        Contact = new OpenApiContact
        {
            Name = "Carlos - Estudiante ITLA",
            Email = "tu-correo@itla.edu.do"
        }
    });
});

// Conexión a SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer("Server=ADOLF\\MSSQLSERVER01;Database=AcademiaMusicaDB;Trusted_Connection=True;TrustServerCertificate=True;"));

// Habilitar permisos para que el navegador no bloquee las peticiones
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// --- 2. CONFIGURACIÓN DEL SERVIDOR (MIDDLEWARE) ---

// Habilitar el uso de archivos estáticos (Busca index.html en la carpeta wwwroot)
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // Ahora Swagger estará en: http://localhost:5000/docs
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
        options.RoutePrefix = "docs";
    });
}

// IMPORTANTE: Cors debe ir antes de Authorization
app.UseCors("AllowAll");

app.UseAuthorization();
app.MapControllers();

// Iniciar la aplicación
app.Run();