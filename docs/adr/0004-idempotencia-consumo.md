# ADR 0004 — Idempotência no consumo de eventos

## Contexto
At-least-once delivery pode entregar duplicado.

## Decisão
Tabela ConsumedEvents (EventId) para deduplicação. Aplicar atualização e registrar consumo na mesma transação.

## Consequências
+ Consumo seguro contra duplicidade
- Tabela adicional e pequena sobrecarga
