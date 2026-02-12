namespace DailyBalanceService.Infrastructure.Db.Entities;

public class DailyBalanceEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MerchantId { get; set; }
    public DateOnly Date { get; set; }
    public decimal Balance { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
