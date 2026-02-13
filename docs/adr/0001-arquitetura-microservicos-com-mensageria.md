# ADR 0001 — Microserviços com mensageria para desacoplamento

## Contexto
Foi solicitado dois serviços e imposto que o serviço de lançamentos não dependa da disponibilidade do consolidado.

## Decisão
Adotar dois serviços (TransactionService e DailyBalanceService) integrados via mensageria (RabbitMQ).

## Consequências
+ Cumpre NFR de independência operacional
+ Permite escalar leitura separadamente
- Consistência eventual
- Aumenta complexidade operacional
