# 07 — Eventos, Outbox e Idempotência no Consumo

## 1. Por que eventos?
O consolidado diário não deve bloquear lançamentos.
Logo, a integração é assíncrona.

## 2. Evento TransactionCreated
Fila: `transactions.created`

Contrato (JSON):
- EventId (GUID)
- TransactionId (GUID)
- MerchantId (GUID)
- Type: "credit" | "debit"
- Amount (decimal)
- OccurredOn (date)
- CreatedAt (timestamp)

## 3. Publicação via Outbox (TransactionService)
Ao criar transação:
1) grava Transaction
2) grava OutboxMessage com payload do evento
3) worker lê pendências e publica no RabbitMQ
4) marca ProcessedOn após publish

Benefícios:
- se MQ cair, eventos não se perdem
- o sistema continua operando (writes)

Trade-offs:
- processamento assíncrono: pode haver atraso de segundos
- exige tabela e worker

## 4. Semântica de entrega
- Broker + consumer configurado como:
  - queue durable
  - mensagem persistent
  - ack manual
- Isso implementa at-least-once delivery.

Logo, duplicidade é possível.
A solução exige idempotência no consumo.

## 5. Idempotência do consumo (DailyBalanceService)
Estratégia:
- cada evento possui EventId
- antes de aplicar, verificar se EventId já foi consumido (ConsumedEvents)
- aplicar atualização e registrar ConsumedEvent na mesma transação

Resultado:
- evento duplicado não duplica saldo

## 6. Reprocessamento / falhas
Em caso de falha no handler:
- message NACK com requeue=true
- RabbitMQ tentará entregar novamente

Em produção, recomenda-se:
- Dead Letter Queue (DLQ)
- retry com backoff
- circuit breaker
- métricas de poison messages

## 7. Relação com NFRs do desafio
- TransactionService não depende do consolidado (desacoplamento)
- Consolidado suporta carga e reprocessos com baixa perda
