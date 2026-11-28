using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Registro del DbContext con SQLite usando la cadena CalculadoraConnection de appsettings.json
builder.Services.AddDbContext<CalculadoraDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CalculadoraConnection")));

// Se registran los operadores y el motor RPN como Singleton porque no mantienen estado mutable entre peticiones;
// cada evaluación crea su propia pila local en memoria.
builder.Services.AddSingleton<IOperador, Suma>();
builder.Services.AddSingleton<IOperador, Resta>();
builder.Services.AddSingleton<IOperador, Multiplicacion>();
builder.Services.AddSingleton<IOperador, Division>();
builder.Services.AddSingleton<IOperador, Potencia>();
builder.Services.AddSingleton<IRpnService, RpnService>();

// El servicio de operaciones se registra como Scoped para compartir el ciclo de vida del DbContext por petición HTTP.
builder.Services.AddScoped<IOperacionService, OperacionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
