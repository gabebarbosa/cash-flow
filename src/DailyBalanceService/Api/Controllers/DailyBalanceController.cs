using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailyBalanceService.Infrastructure.Db;

namespace DailyBalanceService.Api.Controllers;

[ApiController]
[Route("balances")]
public sealed class DailyBalanceController : ControllerBase
{
    [HttpGet("{merchantId:guid}/{date}")]
    public async Task<IActionResult> Get(
        Guid merchantId,
        DateOnly date,
        [FromServices] BalanceDbContext db,
        CancellationToken ct)
    {
        var row = await db.DailyBalances.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MerchantId == merchantId && x.Date == date, ct);

        if (row is null)
            return Ok(new { merchantId, date, balance = 0m });

        return Ok(new { merchantId, date, balance = row.Balance, updatedAt = row.UpdatedAt });
    }
}
