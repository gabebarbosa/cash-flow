namespace TransactionService.Infrastructure.Db.Entities;

public class OutboxMessageEntity
{
    public Guid Id { get; set; }
    public string Type { get; set; } = default!;
    public string PayloadJson { get; set; } = default!;
    public DateTimeOffset OccurredOn { get; set; }
    public DateTimeOffset? ProcessedOn { get; set; }
}
