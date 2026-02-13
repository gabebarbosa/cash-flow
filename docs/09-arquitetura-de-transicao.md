# 09 — Arquitetura de Transição

## Cenário hipotético
Se existisse um legado monolítico fazendo:
- lançamentos
- consulta consolidada em tempo real

Transição recomendada:
1) Extrair TransactionService (fonte de verdade dos lançamentos)
2) Introduzir eventos TransactionCreated (ainda que inicialmente publicados pelo monólito)
3) Criar DailyBalanceService como projeção (read model)
4) Migrar consultas de saldo para o DailyBalanceService
5) Desativar o consolidado síncrono no legado

Benefícios:
- reduz acoplamento gradualmente
- permite rollout controlado
- reduz risco operacional

Trade-offs:
- duplicidade temporária de fontes de consulta
- exige estratégia de “feature flags” e validação paralela