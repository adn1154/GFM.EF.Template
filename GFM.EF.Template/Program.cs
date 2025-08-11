using GFM.EF.Template.Application.Interfaces;
using GFM.EF.Template.Application.UseCases;
using GFM.EF.Template.Domain.Entities;
using GFM.EF.Template.Domain.Interfaces;
using GFM.EF.Template.Infrastructure.Data;
using GFM.EF.Template.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configure Entity Framework
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Register services
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IOrdenCompraService, OrdenCompraService>();

builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "GFM Template API",
        Version = "v1",
        Description = "API para gestión de Clientes y Órdenes de Compra - Clean Architecture con KISS",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "GFM Team",
            Email = "soporte@gfm.com"
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GFM Template API v1");
        c.RoutePrefix = string.Empty; // Swagger UI en la raíz
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();