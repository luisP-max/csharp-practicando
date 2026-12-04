using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using ProductApi.API.Middlewares;
using ProductApi.Application.Interfaces;
using ProductApi.Application.Services;
using ProductApi.Infrastructure.Persistence;
using ProductApi.Infrastructure.Repositories;
using ProductApi.Infrastructure.Services;

// Carga el archivo .env buscando hacia arriba desde ProductApi.API hasta la raíz
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar PostgreSQL con Entity Framework Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Registrar Inyección de Dependencias
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IBlobStorageService, AzureBlobStorageService>();
builder.Services.AddScoped<IProductService, ProductService>();

// 3. Configurar Controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. Middleware Global de Excepciones
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
