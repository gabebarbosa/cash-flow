# Documentação do Projeto — Cash Flow (Desafio Arquiteto de Soluções)

Este repositório implementa uma solução para controle de fluxo de caixa diário, com lançamentos (crédito/débito) e consolidação diária de saldo.

A documentação está organizada para leitura cobrindo:
- Contexto, domínios e capacidades de negócio
- Requisitos funcionais e não-funcionais
- Arquitetura alvo (visão lógica, processos, integrações)
- Decisões, trade-offs e ADRs
- Runbook (como rodar local, como operar)
- Tratamento de erros
- Eventos, Outbox e idempotência no consumo
- Testes
- Arquitetura de transição
- Custos e dimensionamento
- Observabilidade
- Segurança
- Evoluções futuras

## Conteúdo
1. docs/01-contexto-capacidades-e-dominios.md
2. docs/02-requisitos-funcionais-e-nao-funcionais.md
3. docs/03-arquitetura-alvo.md
4. docs/04-decisoes-e-tradeoffs.md
5. docs/05-runbook.md
6. docs/06-padrao-de-erros-rfc7807.md
7. docs/07-eventos-e-idempotencia-consumo.md
8. docs/08-testes.md
9. docs/09-arquitetura-de-transicao.md
10. docs/10-custos-e-dimensionamento.md
11. docs/11-observabilidade.md
12. docs/12-seguranca.md
13. docs/13-evolucoes-futuras.md

## ADRs
- docs/adr/0001-arquitetura-microservicos-com-mensageria.md
- docs/adr/0002-outbox-para-publicacao-de-eventos.md
- docs/adr/0003-idempotencia-api.md
- docs/adr/0004-idempotencia-consumo.md
- docs/adr/0005-postgres-por-servico.md

## Método de trabalho (EPER)
Este projeto foi conduzido seguindo EPER:
- Entender: requisitos e NFRs do desafio
- Planejar: decomposição por fases e validação incremental
- Executar: implementação por partes com testes
- Revisar: documentação, trade-offs e cobertura de requisitos
