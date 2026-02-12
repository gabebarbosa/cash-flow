# 06 - Padrão de Erros (RFC 7807)

Todos os serviços retornam erros no formato `application/problem+json` (ProblemDetails).

Campos:
- type: link para o status
- title: resumo do erro
- status: código HTTP
- detail: mensagem detalhada
- instance: path da requisição
- extensions.traceId: id de rastreio

Códigos mapeados:
- 400: validação
- 404: recurso não encontrado
- 409: conflito (ex.: idempotência !!!!!!!!!!!!!!!!!!!!!)
- 500: erro interno
