namespace TransactionService.Api.Contracts;

public sealed record CreateTransactionRequest(
    Guid MerchantId,
    string Type,
    decimal Amount,
    DateOnly OccurredOn,
    string? Description
);
