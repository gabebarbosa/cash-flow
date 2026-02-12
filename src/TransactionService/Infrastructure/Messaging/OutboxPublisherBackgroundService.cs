using System.Text;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using TransactionService.Infrastructure.Db;

namespace TransactionService.Infrastructure.Messaging;

public sealed class OutboxPublisherBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RabbitMqConnectionFactory _rabbit;

    public OutboxPublisherBackgroundService(IServiceScopeFactory scopeFactory, RabbitMqConnectionFactory rabbit)
    {
        _scopeFactory = scopeFactory;
        _rabbit = rabbit;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var conn = await _rabbit.CreateConnectionAsync(stoppingToken);
        await using var channel = await conn.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: _rabbit.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken
        );

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublishBatchAsync(channel, stoppingToken);
            }
            catch
            {
            }

            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }

    private async Task PublishBatchAsync(IChannel channel, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TransactionDbContext>();

        var pending = await db.OutboxMessages
            .Where(x => x.ProcessedOn == null)
            .OrderBy(x => x.OccurredOn)
            .Take(20)
            .ToListAsync(ct);

        if (pending.Count == 0)
            return;

        foreach (var msg in pending)
        {
            var body = Encoding.UTF8.GetBytes(msg.PayloadJson);

            var props = new BasicProperties
            {
                DeliveryMode = DeliveryModes.Persistent,
                MessageId = msg.Id.ToString(),
                Type = msg.Type,
                ContentType = "application/json"
            };

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: _rabbit.QueueName,
                mandatory: false,
                basicProperties: props,
                body: body,
                cancellationToken: ct
            );

            msg.ProcessedOn = DateTimeOffset.UtcNow;
        }

        await db.SaveChangesAsync(ct);
    }
}
