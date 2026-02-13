# Cash Flow (.NET 8)

Solução em **.NET 8 (C#)** para:
- **lançamentos** (crédito/débito) por comerciante
- **consolidação diária** (saldo por dia)

A arquitetura foi desenhada para atender um NFR central: **o serviço de lançamentos não pode depender da disponibilidade do consolidado diário**. A integração entre serviços é **assíncrona via RabbitMQ**, com **Outbox** e **idempotência** ponta a ponta.

> Documentação completa: veja `docs/00-indice.md`.

---

## Serviços
- **TransactionService** (write model): registra transações com **idempotência** (`Idempotency-Key`)
- **DailyBalanceService** (read model): consome eventos e mantém **saldo diário** com consumo **idempotente**

Detalhes: `docs/01-contexto-capacidades-e-dominios.md` e `docs/03-arquitetura-alvo.md`.

---

## Como rodar localmente

### Pré-requisitos
- .NET SDK 8
- Docker Desktop

### 1) Subir infra (Postgres + RabbitMQ)

docker compose -f deploy/docker-compose.yml up -d

### 2) Aplicar migrations
dotnet ef database update --project src/TransactionService --startup-project src/TransactionService
dotnet ef database update --project src/DailyBalanceService --startup-project src/DailyBalanceService

### 3) Rodar serviços
dotnet run --project src/TransactionService
dotnet run --project src/DailyBalanceService


Runbook completo (inclui troubleshooting): docs/05-runbook.md.

### Endpoints principais

TransactionService

POST /transactions (idempotente via Idempotency-Key)

GET /transactions/{id}

DailyBalanceService

GET /balances/{merchantId}/{date} (date: YYYY-MM-DD)

Exemplos de curl: docs/05-runbook.md.

### Conceitos-chave implementados

Idempotência da API: docs/04-decisoes-e-tradeoffs.md e docs/adr/0003-idempotencia-api.md

Eventos + Outbox: docs/07-eventos-e-idempotencia-consumo.md e docs/adr/0002-outbox-para-publicacao-de-eventos.md

Idempotência no consumo: docs/07-eventos-e-idempotencia-consumo.md e docs/adr/0004-idempotencia-consumo.md

RFC 7807 (ProblemDetails): docs/06-padrao-de-erros-rfc7807.md

### Testes
dotnet test


Detalhes: docs/08-testes.md.

### Documentação (índice)

docs/00-indice.md (comece por aqui)

docs/02-requisitos-funcionais-e-nao-funcionais.md (rastreabilidade do desafio)

docs/03-arquitetura-alvo.md (desenho da solução)

docs/04-decisoes-e-tradeoffs.md (decisões e trade-offs)

docs/adr/ (ADRs)
