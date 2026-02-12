namespace DailyBalanceService.Application.Events;

public sealed record TransactionCreatedEvent(
    Guid EventId,
    Guid TransactionId,
    Guid MerchantId,
    string Type,
    decimal Amount,
    DateOnly OccurredOn,
    DateTimeOffset CreatedAt
);
