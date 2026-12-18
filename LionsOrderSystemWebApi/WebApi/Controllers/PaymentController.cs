using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PaymentController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public PaymentController()
    {
        _dbContext = new AppDbContext(new DbContextOptions<AppDbContext>());
    }

    [HttpGet("GetPayment/{id}")]
    public async Task<ActionResult<Betalinger?>> GetPayment(int id)
    {
        try
        {
            var betalinger = _dbContext.Betalinger.FirstOrDefault(t => t.id == id);
            return await Task.FromResult(Ok(betalinger));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetPayment: {ex}");
            return NotFound("Fejlede under GetPayment");
        }
    }

    [HttpPost("SetPayment")]
    public async Task<ActionResult<bool>> SetPayment(Betalinger betaling)
    {
        try
        {
            var dbBetaling = _dbContext.Betalinger.FirstOrDefault(t => t.id == betaling.id);
            if (dbBetaling is null || dbBetaling.id != betaling.id)
            {
                return await Task.FromResult(Ok(false));
            }

            dbBetaling.bank = betaling.bank;
            dbBetaling.mobilepay = betaling.mobilepay;
            dbBetaling.kreditkort = betaling.kreditkort;
            dbBetaling.kontant = betaling.kontant;
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under SetPayment: {ex}");
            return NotFound("Fejlede under SetPayment");
        }
    }
}
