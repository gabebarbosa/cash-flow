# 13 — Evoluções Futuras

## Funcionais
- Relatórios por período (semanal/mensal)
- Estornos/ajustes (transaction reversal)
- Categorias e centros de custo
- Importação em lote

## Técnicas
- DLQ + retry/backoff
- OpenTelemetry completo
- Testcontainers para integração (Postgres + Rabbit)
- Cache no DailyBalanceService para leituras frequentes
- Otimização do Outbox (batching, índices, retenção e cleanup)

## Qualidade
- Contratos versionados (event versioning)
- Schema Registry (opcional)
- Auditoria e reconciliação (rebuild de projeção a partir do ledger)
