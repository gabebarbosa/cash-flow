# 00 - Contexto

## Problema
Um comerciante precisa controlar o fluxo de caixa diário com lançamentos (débitos e créditos) e obter um consolidado diário.

## Direcionadores arquiteturais (NFRs)
- O serviço de lançamentos não pode ficar indisponível se o consolidado cair.
- Em pico, o consolidado recebe 50 req/s com até 5% de perda tolerada.

## Método
EPER: Entender, Planejar, Executar, Revisar
