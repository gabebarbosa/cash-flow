namespace TransactionService.Api.Contracts;

public sealed record TransactionResponse(
    Guid Id,
    Guid MerchantId,
    string Type,
    decimal Amount,
    DateOnly OccurredOn,
    string? Description,
    DateTimeOffset CreatedAt
);
