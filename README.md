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


## Exemplos (curl)

### Criar transação (idempotente)
```bash
curl -i -X POST "http://localhost:5000/transactions" \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: 123abc" \
  -d '{
    "merchantId": "00000000-0000-0000-0000-000000000001",
    "type": "credit",
    "amount": 10.0,
    "occurredOn": "2026-02-12",
    "description": "venda"
  }'
