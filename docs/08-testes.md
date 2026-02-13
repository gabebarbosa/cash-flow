# 08 — Testes

## 1. Objetivos de teste
Grantir:
- idempotência do endpoint (risco de duplicidade financeira)
- idempotência do consumo (eventos duplicados no at-least-once)

## 2. TransactionService
### 2.1. Testes de idempotência da API
- mesma Idempotency-Key + mesmo payload => mesma resposta (mesmo TransactionId)
- mesma Idempotency-Key + payload diferente => 409 ProblemDetails

Tipo:
- integração mínima via WebApplicationFactory
- alternativa: testes de serviço com DbContext isolado

## 3. DailyBalanceService
### 3.1. Teste do handler idempotente
Testa diretamente o TransactionCreatedHandler com EF InMemory:
- processa o mesmo evento duas vezes
- saldo deve mudar apenas uma vez
- ConsumedEvents deve ter apenas 1 registro

## 4. Rodar testes

dotnet test
