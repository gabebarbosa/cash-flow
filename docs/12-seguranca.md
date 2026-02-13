# 12 — Segurança

## Ameaças típicas
- falsificação de eventos (producer malicioso)
- replay de mensagens
- vazamento de credenciais de banco/broker
- tráfego interno sem criptografia

## Controles recomendados
### 1) API externa
- autenticação: OAuth2/JWT
- autorização por merchantId (scopes/claims)
- rate limit e proteção anti-abuso
- validação e sanitização de input

### 2) Integração via RabbitMQ
- TLS entre serviços e broker
- credenciais por serviço (least privilege)
- vhosts e policies
- assinatura do payload (HMAC) ou envelope assinado
- incluir timestamp e nonce para mitigar replay
- DLQ para mensagens problemáticas (evitar loop infinito)

### 3) Banco de dados
- secrets em secret manager (não em appsettings commitado)
- rotação de credenciais
- criptografia em repouso gerenciado e em trânsito

## Por que não implementado, TODO
Inicialmente não foi exigido autenticação, mas a documentação registra o caminho “production-grade”.
