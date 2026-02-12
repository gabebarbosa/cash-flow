using Microsoft.EntityFrameworkCore;
using DailyBalanceService.Application.Events;
using DailyBalanceService.Infrastructure.Db;
using DailyBalanceService.Infrastructure.Db.Entities;

namespace DailyBalanceService.Application.Handlers;

public sealed class TransactionCreatedHandler
{
    private readonly BalanceDbContext _db;

    public TransactionCreatedHandler(BalanceDbContext db)
    {
        _db = db;
    }

    public async Task HandleAsync(TransactionCreatedEvent evt, CancellationToken ct)
    {
        var already = await _db.ConsumedEvents.AsNoTracking()
            .AnyAsync(x => x.EventId == evt.EventId, ct);

        if (already)
            return;

        var delta = evt.Type == "credit" ? evt.Amount : -evt.Amount;

        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        var alreadyInTx = await _db.ConsumedEvents.AsNoTracking()
            .AnyAsync(x => x.EventId == evt.EventId, ct);

        if (alreadyInTx)
        {
            await tx.CommitAsync(ct);
            return;
        }

        var row = await _db.DailyBalances
            .FirstOrDefaultAsync(x => x.MerchantId == evt.MerchantId && x.Date == evt.OccurredOn, ct);

        if (row is null)
        {
            row = new DailyBalanceEntity
            {
                MerchantId = evt.MerchantId,
                Date = evt.OccurredOn,
                Balance = delta,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            _db.DailyBalances.Add(row);
        }
        else
        {
            row.Balance += delta;
            row.UpdatedAt = DateTimeOffset.UtcNow;
        }

        _db.ConsumedEvents.Add(new ConsumedEventEntity
        {
            EventId = evt.EventId,
            ConsumedAt = DateTimeOffset.UtcNow
        });

        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
}
