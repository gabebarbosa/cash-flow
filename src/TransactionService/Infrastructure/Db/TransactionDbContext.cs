using Microsoft.EntityFrameworkCore;
using TransactionService.Infrastructure.Db.Entities;

namespace TransactionService.Infrastructure.Db;

public class TransactionDbContext : DbContext
{
    public TransactionDbContext(DbContextOptions<TransactionDbContext> options) : base(options) { }

    public DbSet<TransactionEntity> Transactions => Set<TransactionEntity>();
    public DbSet<IdempotencyKeyEntity> IdempotencyKeys => Set<IdempotencyKeyEntity>();
    public DbSet<OutboxMessageEntity> OutboxMessages => Set<OutboxMessageEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IdempotencyKeyEntity>()
            .HasIndex(x => new { x.MerchantId, x.Key })
            .IsUnique();

        modelBuilder.Entity<TransactionEntity>()
            .HasIndex(x => new { x.MerchantId, x.OccurredOn });

        modelBuilder.Entity<OutboxMessageEntity>()
            .HasIndex(x => x.ProcessedOn);
    }
}
