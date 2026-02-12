using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TransactionService.Infrastructure.Db;
using TransactionService.Infrastructure.Db.Entities;
using TransactionService.Api.Middleware;

namespace TransactionService.Application.Idempotency;

public sealed class IdempotencyService
{
    private readonly TransactionDbContext _db;

    public IdempotencyService(TransactionDbContext db)
    {
        _db = db;
    }

    public static string HashRequest(object request)
    {
        var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexString(bytes);
    }

    public async Task<string?> TryGetExistingResponseAsync(Guid merchantId, string key, string requestHash, CancellationToken ct)
    {
        var existing = await _db.IdempotencyKeys
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MerchantId == merchantId && x.Key == key, ct);

        if (existing is null)
            return null;

        if (!string.Equals(existing.RequestHash, requestHash, StringComparison.Ordinal))
            throw new ConflictException("Idempotency-Key já foi usada com payload diferente.");

        return existing.ResponseJson;
    }

    public async Task StoreCompletedAsync(Guid merchantId, string key, string requestHash, string responseJson, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;

        var entity = new IdempotencyKeyEntity
        {
            MerchantId = merchantId,
            Key = key,
            RequestHash = requestHash,
            Status = "completed",
            ResponseJson = responseJson,
            CreatedAt = now,
            ExpiresAt = now.AddDays(7)
        };

        _db.IdempotencyKeys.Add(entity);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            var existing = await _db.IdempotencyKeys
                .AsNoTracking()
                .FirstAsync(x => x.MerchantId == merchantId && x.Key == key, ct);

            if (!string.Equals(existing.RequestHash, requestHash, StringComparison.Ordinal))
                throw new ConflictException("Idempotency-Key já foi usada com payload diferente.");
        }
    }
}
