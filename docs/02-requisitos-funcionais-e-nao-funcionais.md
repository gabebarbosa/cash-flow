# 02 — Requisitos Funcionais e Não-Funcionais

## 1. Requisitos Funcionais (RF)

### RF01 — Criar lançamento (crédito/débito)
- Entrada: MerchantId, Type (credit/debit), Amount, OccurredOn, Description opcional
- Saída: identificador do lançamento criado e dados principais
- Deve suportar **idempotência** via header Idempotency-Key

Implementação: TransactionService (`POST /transactions`)

### RF02 — Consultar lançamento por Id
- Permite confirmar persistência e depuração
Implementação: TransactionService (`GET /transactions/{id}`)

### RF03 — Consolidar saldo diário
- Atualizar saldo diário com base em lançamentos
- O saldo diário é uma projeção: soma de créditos - soma de débitos por (merchantId, date)
Implementação: DailyBalanceService (consumer de eventos)

### RF04 — Consultar saldo diário por comerciante e data
- Saída: balance (decimal) e updatedAt
Implementação: DailyBalanceService (`GET /balances/{merchantId}/{date}`)

## 2. Requisitos Não-Funcionais (NFR)

### NFR01 — Resiliência / desacoplamento
> O serviço de controle de lançamento não deve ficar indisponível se o consolidado diário cair.

Decisão:
- Comunicação assíncrona via RabbitMQ
- Padrão Outbox no TransactionService para garantir publicação eventual do evento
- DailyBalanceService pode estar fora do ar sem bloquear writes no TransactionService

### NFR02 — Capacidade do consolidado em pico
> Consolidado diário recebe 50 req/s, com no máximo 5% de perda.

Interpretação arquitetural:
- A “perda” pode ocorrer em sistemas assíncronos, mas deve ser limitada.
- A solução implementa consumo com ACK manual + mensagens persistentes.
- A estratégia é “at-least-once delivery” com deduplicação por EventId.

Alvo:
- Reduzir perdas ao mínimo; tolerar falhas temporárias e reprocesso.
- Tornar rastreável qualquer discrepância via observabilidade.

### NFR03 — Segurança (integração)
- Autenticação entre serviços (mTLS ou JWT)
- Controle de origem do evento (assinatura/HMAC)
- Segregação de rede e secrets

Detalhes: docs/12-seguranca.md

## 3. Requisitos de projeto
- Documentação completa: pasta docs/
- README com instruções
- Testes mínimos automatizados
- Justificativa de tecnologias e arquitetura
