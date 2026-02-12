# 03 - Banco de Dados

## TransactionService (txdb)
Tabelas:
- Transactions
- IdempotencyKeys
- OutboxMessages

## DailyBalanceService (baldb)
Tabelas:
- DailyBalances
- ConsumedEvents

## Estratégia
- Bancos separados por serviço para isolamento operacional
- Migrações via EF Core
