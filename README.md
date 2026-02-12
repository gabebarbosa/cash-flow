# Cashflow Architecture

Projeto com dois serviços:
- Transaction Service (lançamentos) — write model + idempotência + outbox
- Daily Balance Service (consolidado diário) — read model + consumo de eventos

## Como rodar (placeholder)
Em breve: docker-compose (Postgres + RabbitMQ) e `dotnet run` para os serviços.

## Documentação
Veja a pasta `docs/`.
