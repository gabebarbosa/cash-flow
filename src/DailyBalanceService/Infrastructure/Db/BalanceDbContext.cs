using Microsoft.EntityFrameworkCore;
using DailyBalanceService.Infrastructure.Db.Entities;

namespace DailyBalanceService.Infrastructure.Db;

public class BalanceDbContext : DbContext
{
    public BalanceDbContext(DbContextOptions<BalanceDbContext> options) : base(options) { }

    public DbSet<DailyBalanceEntity> DailyBalances => Set<DailyBalanceEntity>();
    public DbSet<ConsumedEventEntity> ConsumedEvents => Set<ConsumedEventEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DailyBalanceEntity>()
            .HasIndex(x => new { x.MerchantId, x.Date })
            .IsUnique();

        modelBuilder.Entity<ConsumedEventEntity>()
            .HasIndex(x => x.EventId)
            .IsUnique();
    }
}
