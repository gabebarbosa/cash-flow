# ADR 0005 — Postgres por serviço

## Contexto
Serviços independentes exigem autonomia de dados.

## Decisão
Cada serviço possui seu banco Postgres (ou database isolado em cluster).

## Consequências
+ Isolamento e autonomia
- Cross-query exige integração por eventos/ETL
