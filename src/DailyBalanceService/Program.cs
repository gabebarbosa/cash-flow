using Microsoft.EntityFrameworkCore;
using DailyBalanceService.Infrastructure.Db;
using DailyBalanceService.Api.Middleware;
using DailyBalanceService.Application.Handlers;
using DailyBalanceService.Infrastructure.Messaging;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<TransactionCreatedHandler>();
builder.Services.AddSingleton<RabbitMqConnectionFactory>();
builder.Services.AddHostedService<TransactionCreatedConsumerBackgroundService>();

builder.Services.AddDbContext<BalanceDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("BalanceDb")));

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapControllers();

app.UseMiddleware<ProblemDetailsExceptionMiddleware>();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/_debug/validation", () =>
{
    throw new ValidationException("Exemplo de validação");
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
