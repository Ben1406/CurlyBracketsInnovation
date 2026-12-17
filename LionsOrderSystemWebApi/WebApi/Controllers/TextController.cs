using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TextController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public TextController()
    {
        _dbContext = new AppDbContext(new DbContextOptions<AppDbContext>());
    }

    [HttpGet("GetText/{id}")]
    public async Task<ActionResult<Tekster?>> GetText(int id)
    {
        try
        {
            var tekster = _dbContext.Tekster.FirstOrDefault(t => t.id == id);
            return await Task.FromResult(Ok(tekster));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetText: {ex}");
            return NotFound("Fejlede under GetText");
        }
    }

    [HttpPost("SetText")]
    public async Task<ActionResult<bool>> SetText(Tekster tekst)
    {
        try
        {
            var dbTekst = _dbContext.Tekster.FirstOrDefault(t => t.id == tekst.id);
            if (dbTekst is null || dbTekst.id != tekst.id)
            {
                return await Task.FromResult(Ok(false));
            }

            dbTekst.tekst = tekst.tekst;
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under SetText: {ex}");
            return NotFound("Fejlede under SetText");
        }
    }
}
