# 11 — Observabilidade

## Objetivo
Garantir rastreabilidade ponta a ponta:
- request HTTP -> transaction -> evento -> consumo -> saldo

## Instrumentação recomendada
- CorrelationId / TraceId propagado:
  - incluir traceId no ProblemDetails
  - incluir traceId/correlationId no evento (em produção)
- Logs estruturados (JSON)
- Métricas:
  - taxa de publish do outbox
  - backlog da fila
  - tempo médio “transaction created -> saldo atualizado”
  - taxa de NACK/requeue
- Tracing:
  - OpenTelemetry (ASP.NET + Rabbit instrumentation)

## SLOs sugeridos
- TransactionService:
  - disponibilidade alta
  - p95 latency para POST /transactions
- DailyBalanceService:
  - lag aceitável (ex.: < 5s em pico)
  - erro de consumo < 1%

## Healthchecks
- /health em ambos serviços
Em produção, expandir com:
- health de DB
- health de Rabbit
- readiness/liveness por container
