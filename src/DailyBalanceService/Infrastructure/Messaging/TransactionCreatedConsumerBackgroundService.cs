using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using DailyBalanceService.Application.Events;
using DailyBalanceService.Application.Handlers;

namespace DailyBalanceService.Infrastructure.Messaging;

public sealed class TransactionCreatedConsumerBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RabbitMqConnectionFactory _rabbit;

    public TransactionCreatedConsumerBackgroundService(IServiceScopeFactory scopeFactory, RabbitMqConnectionFactory rabbit)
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

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 10,
            global: false,
            cancellationToken: stoppingToken
        );

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var evt = JsonSerializer.Deserialize<TransactionCreatedEvent>(json)!;

                using var scope = _scopeFactory.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<TransactionCreatedHandler>();

                await handler.HandleAsync(evt, stoppingToken);

                await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
            }
            catch
            {
                await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true, cancellationToken: stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(
            queue: _rabbit.QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken
        );

        await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
    }
}
