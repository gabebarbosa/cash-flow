using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransactionService.Api.Contracts;
using TransactionService.Application.Idempotency;
using TransactionService.Application.Transactions;
using TransactionService.Infrastructure.Db;

namespace TransactionService.Api.Controllers;

[ApiController]
[Route("transactions")]
public sealed class TransactionsController : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create(
        [FromServices] CreateTransactionUseCase useCase,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        [FromBody] CreateTransactionRequest request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return BadRequest(new ProblemDetails { Title = "Idempotency-Key é obrigatório.", Status = 400 });

        var response = await useCase.ExecuteAsync(idempotencyKey.Trim(), request, ct);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TransactionResponse>> GetById(
        [FromServices] TransactionDbContext db,
        Guid id,
        CancellationToken ct)
    {
        var entity = await db.Transactions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null)
            return NotFound();

        return Ok(new TransactionResponse(
            entity.Id, entity.MerchantId, entity.Type, entity.Amount, entity.OccurredOn, entity.Description, entity.CreatedAt
        ));
    }
}
