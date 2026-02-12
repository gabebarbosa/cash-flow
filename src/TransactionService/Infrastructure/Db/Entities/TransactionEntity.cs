namespace TransactionService.Infrastructure.Db.Entities;

public class TransactionEntity
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public string Type { get; set; } = default!;
    public decimal Amount { get; set; }
    public DateOnly OccurredOn { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
