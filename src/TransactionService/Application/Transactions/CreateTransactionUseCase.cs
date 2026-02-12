using System.Text.Json;
using TransactionService.Api.Contracts;
using TransactionService.Application.Idempotency;
using TransactionService.Application.Validation;
using TransactionService.Infrastructure.Db;
using TransactionService.Infrastructure.Db.Entities;
using System.Text.Json;
using TransactionService.Application.Events;
using TransactionService.Infrastructure.Db.Entities;


namespace TransactionService.Application.Transactions;

public sealed class CreateTransactionUseCase
{
    private readonly TransactionDbContext _db;
    private readonly IdempotencyService _idempotency;

    public CreateTransactionUseCase(TransactionDbContext db, IdempotencyService idempotency)
    {
        _db = db;
        _idempotency = idempotency;
    }

    public async Task<TransactionResponse> ExecuteAsync(string idempotencyKey, CreateTransactionRequest request, CancellationToken ct)
    {
        var normalizedType = TransactionValidator.Validate(
            request.MerchantId,
            request.Type,
            request.Amount
        );

        var requestHash = IdempotencyService.HashRequest(new
        {
            request.MerchantId,
            Type = normalizedType,
            request.Amount,
            request.OccurredOn,
            request.Description
        });

        var cached = await _idempotency.TryGetExistingResponseAsync(request.MerchantId, idempotencyKey, requestHash, ct);
        if (cached is not null)
            return JsonSerializer.Deserialize<TransactionResponse>(cached)!;

        var now = DateTimeOffset.UtcNow;

        var entity = new TransactionEntity
        {
            Id = Guid.NewGuid(),
            MerchantId = request.MerchantId,
            Type = normalizedType,
            Amount = request.Amount,
            OccurredOn = request.OccurredOn,
            Description = request.Description,
            CreatedAt = now
        };

        _db.Transactions.Add(entity);
        await _db.SaveChangesAsync(ct);

        var response = new TransactionResponse(
            entity.Id,
            entity.MerchantId,
            entity.Type,
            entity.Amount,
            entity.OccurredOn,
            entity.Description,
            entity.CreatedAt
        );

        var evt = new TransactionCreatedEvent(
            EventId: Guid.NewGuid(),
            TransactionId: entity.Id,
            MerchantId: entity.MerchantId,
            Type: entity.Type,
            Amount: entity.Amount,
            OccurredOn: entity.OccurredOn,
            CreatedAt: entity.CreatedAt
        );

        _db.OutboxMessages.Add(new OutboxMessageEntity
        {
            Id = evt.EventId,
            Type = "TransactionCreated",
            PayloadJson = JsonSerializer.Serialize(evt),
            OccurredOn = DateTimeOffset.UtcNow,
            ProcessedOn = null
        });

        await _db.SaveChangesAsync(ct);


        var responseJson = JsonSerializer.Serialize(response);
        await _idempotency.StoreCompletedAsync(request.MerchantId, idempotencyKey, requestHash, responseJson, ct);

        return response;
    }
}
