using Microsoft.EntityFrameworkCore;
using TransactionService.Infrastructure.Db;
using TransactionService.Api.Middleware;
using TransactionService.Application.Idempotency;
using TransactionService.Application.Transactions;
using TransactionService.Infrastructure.Messaging;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<RabbitMqConnectionFactory>();
builder.Services.AddHostedService<OutboxPublisherBackgroundService>();


builder.Services.AddScoped<IdempotencyService>();
builder.Services.AddScoped<CreateTransactionUseCase>();

builder.Services.AddDbContext<TransactionDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("TxDb")));


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ProblemDetailsExceptionMiddleware>();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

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
