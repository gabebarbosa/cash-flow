# 04 — Decisões Arquiteturais e Trade-offs

## 1. Por que dois serviços (e não monólito)?
Os RFs exigem “serviço de lançamentos” e “serviço do consolidado”.
Além disso, impõe um NFR de independência operacional.

### Benefícios
- Cumpre o NFR: queda do consolidado não derruba lançamentos
- Evolução independente do read model
- Permite escalar leitura separadamente

### Trade-offs
- Complexidade de operação (2 deploys, 2 bancos)
- Consistência eventual (saldo diário pode atrasar alguns segundos)
- Necessidade de mensageria e mecanismos de deduplicação

## 2. Por que mensageria (RabbitMQ)?
### Benefícios
- Desacoplamento temporal: consolidado não é “chamado” sincronicamente
- Buffer natural de pico e retentativas
- Modelo comum em instituições financeiras com rocessamento assíncrono e auditável

### Trade-offs
- Modelo “eventual consistency”
- Precisamos lidar com duplicidade e reprocesso
- Observabilidade e DLQ tornam-se importantes em produção

## 3. Por que Outbox?
Outbox evita perda silenciosa de eventos.

### Benefícios
- Publicação eventual garantida
- Permite retry controlado
- Permite operar mesmo com MQ fora do ar

### Trade-offs
- Implementa um worker e uma tabela adicional
- Eventual duplicidade, tratada no consumo

## 4. Idempotência: por que e como
Clientes e gateways fazem retries (timeout, 502, rede).
Sem idempotência, duplicidade de débito/crédito é risco financeiro.

Decisão:
- `Idempotency-Key` obrigatório no POST /transactions
- Guardar `RequestHash` e `ResponseJson`
- Requisição repetida retorna a mesma resposta
- Requisição com mesma key e payload diferente retorna 409

Trade-off:
- Precisa tabela adicional e armazenamento de resposta (limitado por TTL)

## 5. Banco por serviço (Postgres)
### Benefícios
- Autonomia e isolamento (falhas/locks/uso de recursos isolados)
- Evolução independente de schema
- Custo

### Trade-offs
- Relatórios cross-service exigem eventos ou um data warehouse
- Precisa governança de dados e rastreabilidade

## 6. RFC 7807 (ProblemDetails)
Padroniza erros e facilita observabilidade e consumo de API.

Trade-off:
- Exige disciplina para mapear exceções e manter consistência
