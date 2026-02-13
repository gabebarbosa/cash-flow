# 05 — Runbook (Como rodar e operar localmente)

## 1. Pré-requisitos
- .NET SDK 8
- Docker Desktop
- Git
- dotnet-ef instalado globalmente ou pacote Design referenciado no projeto

## 2. Infra local (Postgres + RabbitMQ)
Subir serviços de infraestrutura:

docker compose -f deploy/docker-compose.yml up -d
docker ps

Portas esperadas:

Postgres Transaction DB: localhost:15433

Postgres Balance DB: localhost:15434

RabbitMQ: localhost:5672

RabbitMQ Management: http://localhost:15672
 (guest/guest)

## 3. Configurações (appsettings)

TransactionService:

ConnectionStrings: TxDb = Host=localhost;Port=15433;Database=txdb;Username=tx;Password=tx

RabbitMq: HostName=localhost;Port=5672;UserName=guest;Password=guest;Queue=transactions.created

DailyBalanceService:

ConnectionStrings: BalanceDb = Host=localhost;Port=15434;Database=baldb;Username=bal;Password=bal

RabbitMq: HostName=localhost;Port=5672;UserName=guest;Password=guest;Queue=transactions.created

## 4. Migrations / banco

Aplicar migrations TransactionService:

dotnet ef database update --project src/TransactionService --startup-project src/TransactionService

Aplicar migrations DailyBalanceService:

dotnet ef database update --project src/DailyBalanceService --startup-project src/DailyBalanceService

## 5. Executar serviços

Terminal 1:

dotnet run --project src/TransactionService


Terminal 2:

dotnet run --project src/DailyBalanceService


Verificar health:

curl -i http://localhost:5000/health
curl -i http://localhost:5001/health


(Portas podem variar conforme launchSettings do Visual Studio)

## 6. Fluxo end-to-end

Criar transação:

curl -i -X POST "http://localhost:5000/transactions" \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: e2e-001" \
  -d '{
    "merchantId": "00000000-0000-0000-0000-000000000001",
    "type": "credit",
    "amount": 10.0,
    "occurredOn": "2026-02-12",
    "description": "venda"
  }'


Consultar saldo diário:

curl -i "http://localhost:5001/balances/00000000-0000-0000-0000-000000000001/2026-02-12"

## 7. Troubleshooting
7.1. Erro 28P01 (password authentication failed)

Validar que portas e users/senhas estão consistentes em:

appsettings.json e appsettings.Development.json

Validar que não há conflito de porta no host.

Preferir portas altas (15433/15434).

7.2. RabbitMQ.Client API mudou

O projeto usa APIs async (CreateConnectionAsync/CreateChannelAsync, consumer ReceivedAsync).

Se ocorrer erro de assinatura, valide a versão do pacote RabbitMQ.Client.

## 8. Rodar testes
dotnet test
