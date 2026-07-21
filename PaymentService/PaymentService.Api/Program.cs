using Microsoft.EntityFrameworkCore;
using PaymentService.Application.Commands;
using PaymentService.Application.Interfaces;
using PaymentService.Infrastructure.Persistence;
using PaymentService.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar Controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Configurar Base de Datos en Memoria (Versión 8.0.11)
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseInMemoryDatabase("PaymentsDb"));

// 3. Inyección de Dependencias (Ciclo de vida Scoped para el Repositorio)
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// 4. Configurar MediatR (Apuntando al assembly de Application)
builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssembly(typeof(ProcessPaymentCommand).Assembly));
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


var app = builder.Build();

app.UseExceptionHandler();

// Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();