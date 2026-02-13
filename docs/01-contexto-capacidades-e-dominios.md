# 01 — Contexto, Capacidades e Domínios

## 1. Contexto do negócio
Um comerciante precisa controlar o fluxo de caixa diário:
- Registrar lançamentos de **crédito** e **débito**
- Consultar um consolidado diário com o **saldo do dia**, somando créditos e débitos

Esse contexto é típico de “Cash Flow / Ledger simplificado”, onde:
- O registro de lançamentos é a fonte de verdade transacional (write model)
- O consolidado diário é uma projeção (read model) para consulta rápida

## 2. Capacidades de negócio
### 2.1. Controle de Lançamentos
- Registrar crédito/débito
- Garantir consistência do dado de lançamento
- Garantir idempotência para evitar duplicidade operacional (retries, timeouts)

### 2.2. Consolidação Diária
- Atualizar saldo diário a partir dos lançamentos
- Disponibilizar consulta do saldo diário por comerciante e data
- Suportar carga de leitura com eficiência (read model simples)

## 3. Domínios funcionais
### 3.1. Domínio: Transaction (Lançamentos)
Responsável por:
- Receber requisições de criação de lançamentos
- Persistir lançamentos no seu banco
- Publicar evento de domínio/integração (TransactionCreated)

### 3.2. Domínio: Daily Balance (Consolidado)
Responsável por:
- Consumir eventos TransactionCreated
- Atualizar a projeção de saldo diário
- Permitir consulta ao saldo diário

## 4. Bounded Contexts e responsabilidades
### 4.1. TransactionService
- Bounded Context: **Transactions**
- Fonte de verdade dos lançamentos (sistema de registro)

### 4.2. DailyBalanceService
- Bounded Context: **DailyBalances**
- Projeção derivada do fluxo de eventos (sistema de consulta)

## 5. Motivação para separação em dois serviços
- O serviço de lançamentos **não pode ficar indisponível** se o consolidado cair

Logo, separar os serviços e desacoplar via mensageria é a decisão mais direta para cumprir o NFR.
