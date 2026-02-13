# 03 — Arquitetura Alvo (Target Architecture)

## 1. Visão geral
Arquitetura composta por 2 serviços, cada um com seu banco:
- TransactionService (write model)
- DailyBalanceService (read model/projeção)

Integração:
- RabbitMQ com fila durable `transactions.created`
- Padrão Outbox no TransactionService para publicação confiável

## 2. Diagrama lógico (texto)
[Client]
  |
  | HTTP (REST)
  v
[TransactionService] ----(Outbox table)----> [OutboxPublisher Worker] ---> RabbitMQ Queue (durable)
                                                                              |
                                                                              | Consumer (manual ACK)
                                                                              v
                                                                   [DailyBalanceService] ---> [BalanceDb]

## 3. Fluxo principal (criação de transação)
1. Client chama `POST /transactions` com Idempotency-Key
2. TransactionService valida request e aplica idempotência:
   - mesma key + mesmo payload -> retorna resposta anterior
   - mesma key + payload diferente -> 409 Conflict (ProblemDetails)
3. TransactionService grava:
   - Transaction (tabela Transactions)
   - OutboxMessage (tabela OutboxMessages) com evento TransactionCreated
4. Worker (BackgroundService) lê Outbox pendente e publica no RabbitMQ
5. DailyBalanceService consome TransactionCreated:
   - aplica delta no DailyBalance (credit +, debit -)
   - registra ConsumedEvent(EventId) para deduplicação
   - ACK da mensagem

## 4. Padrões aplicados
- API idempotente (Idempotency-Key + hash do payload)
- Outbox (garantia de publicação eventual mesmo com MQ indisponível)
- At-least-once delivery (mensageria) + idempotência no consumo
- RFC 7807 ProblemDetails para padronização de erro

## 5. Por que este desenho atende os NFRs
- Se o DailyBalanceService cair, o TransactionService continua aceitando writes.
- Se o RabbitMQ cair, as transações continuam sendo gravadas; eventos acumulam no Outbox.
- Quando MQ voltar, o worker publica pendências.
- O consolidado suporta reprocessos e duplicidades por deduplicação via ConsumedEvents.

## 6. Limitações assumidas, TODO
- Sem autenticação de usuários finais (poderia ser OAuth2/JWT)
- Sem DLQ/backoff sofisticado (mas o design prevê)
- Sem observabilidade completa (há plano e pontos de instrumentação)
