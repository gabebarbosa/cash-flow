# Cashflow Architecture

Projeto com dois serviços:
- Transaction Service (lançamentos) — write model + idempotência + outbox
- Daily Balance Service (consolidado diário) — read model + consumo de eventos

## Como rodar (infra local)
### Subir dependências (PostgreSQL + RabbitMQ)
```bash
docker compose -f deploy/docker-compose.yml up -d
## Documentação
Veja a pasta `docs/`.
