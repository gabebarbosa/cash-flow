namespace TransactionService.Infrastructure.Db.Entities;

public class IdempotencyKeyEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MerchantId { get; set; }
    public string Key { get; set; } = default!;
    public string RequestHash { get; set; } = default!;
    public string Status { get; set; } = default!;
    public string? ResponseJson { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
}
