# ADR 0002 — Outbox para publicação de eventos

## Contexto
Sem outbox, existe risco de perda de evento ou inconsistência entre DB e broker.

## Decisão
Persistir eventos em OutboxMessages e publicar via worker.

## Consequências
+ Publicação eventual garantida
+ Melhor resiliência a falhas do broker
- Worker adicional e tabela extra
