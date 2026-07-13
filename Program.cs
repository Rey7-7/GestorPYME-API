using InventoryApi.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);
// Le decimos a .NET que use tu InventarioContext conectado a SQL Server
builder.Services.AddDbContext<InventarioContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddScoped<InventoryApi.Repotories.IProductoRepository, InventoryApi.Repotories.ProductoRepository>();
builder.Services.AddScoped<InventoryApi.Repotories.ICategoriaRepository, InventoryApi.Repotories.CategoriaRepository>();
builder.Services.AddScoped<InventoryApi.Repotories.IProveedorRepository, InventoryApi.Repotories.ProveedorRepository>();
builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssemblyContaining<InventoryApi.Validators.ProductoCreateDTOValidator>();
builder.Services.AddAutoMapper(typeof(Program));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Esto genera el archivo JSON oculto
    app.MapScalarApiReference(); // <- AGREGA ESTA LÍNEA. Esto dibuja la interfaz web moderna
}

app.UseHttpsRedirection();

app.UseMiddleware<InventoryApi.Middlewares.ExceptionMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
