namespace DailyBalanceService.Infrastructure.Db.Entities;

public class ConsumedEventEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public DateTimeOffset ConsumedAt { get; set; }
}
