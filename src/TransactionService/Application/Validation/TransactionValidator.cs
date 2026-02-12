using TransactionService.Api.Middleware;

namespace TransactionService.Application.Validation;

public static class TransactionValidator
{
    public static string Validate(Guid merchantId, string type, decimal amount)
    {
        if (merchantId == Guid.Empty)
            throw new ValidationException("MerchantId é obrigatório.");

        if (string.IsNullOrWhiteSpace(type))
            throw new ValidationException("Type é obrigatório.");

        var normalized = type.Trim().ToLowerInvariant();
        if (normalized is not ("credit" or "debit"))
            throw new ValidationException("Type deve ser 'credit' ou 'debit'.");

        if (amount <= 0)
            throw new ValidationException("Amount deve ser maior que zero.");

        return normalized;
    }

}
