# 10 — Custos e Dimensionamentos

## Premissas
- Consolidado recebe ~50 req/s em pico (leitura)
- Writes (lançamentos) variam, mas precisam alta disponibilidade

## Componentes e custo relativo (visão qualitativa)
- 2 serviços .NET 8 (CPU/mem moderados)
- 2 Postgres (pode ser 1 cluster com 2 databases em produção, mantendo isolamento lógico)
- RabbitMQ (1 cluster pequeno com HA em prod)

## Dimensionamento inicial (referência)
- TransactionService: 2 réplicas (auto-scale por CPU/latência)
- DailyBalanceService: 2 réplicas consumer (auto-scale por backlog da fila)
- Postgres: instância gerenciada (ou 2 schemas isolados em cluster com recursos garantidos)
- RabbitMQ: 3 nós (HA) em produção

## Observação sobre “até 5% de perda”
A arquitetura visa reduzir perdas ao mínimo:
- durable queue + persistent messages + ack manual
- outbox para não perder publicação
- deduplicação no consumo

Onde poderia ocorrer “perda” real:
- misconfig de durable/persistent
- falhas sem DLQ/retentativa
- problemas de rede sem observabilidade

Mitigação:
- DLQ + alertas + replay + auditoria via outbox/consumed events