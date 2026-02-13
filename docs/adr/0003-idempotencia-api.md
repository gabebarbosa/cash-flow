# ADR 0003 — Idempotência no POST /transactions

## Contexto
Retries são comuns em redes e integrações; duplicidade de lançamento é risco.

## Decisão
Idempotency-Key obrigatório + RequestHash + ResponseJson.
- mesma key/payload -> mesma resposta
- mesma key/payload diferente -> 409

## Consequências
+ Evita duplicidade financeira
+ Comportamento previsível para clientes
- Persistência de resposta e TTL
