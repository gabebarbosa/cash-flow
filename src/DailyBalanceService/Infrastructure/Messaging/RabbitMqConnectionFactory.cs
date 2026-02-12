using RabbitMQ.Client;

namespace DailyBalanceService.Infrastructure.Messaging;

public sealed class RabbitMqConnectionFactory
{
    private readonly IConfiguration _config;

    public RabbitMqConnectionFactory(IConfiguration config)
    {
        _config = config;
    }

    public string QueueName =>
        _config.GetSection("RabbitMq")["Queue"] ?? "transactions.created";

    public async Task<IConnection> CreateConnectionAsync(CancellationToken ct)
    {
        var section = _config.GetSection("RabbitMq");

        var factory = new ConnectionFactory
        {
            HostName = section["HostName"] ?? "localhost",
            Port = int.TryParse(section["Port"], out var p) ? p : 5672,
            UserName = section["UserName"] ?? "guest",
            Password = section["Password"] ?? "guest"
        };

        return await factory.CreateConnectionAsync(ct);
    }
}
