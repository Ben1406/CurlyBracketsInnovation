using WebApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AddressesController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public AddressesController()
    {
        _dbContext = new AppDbContext(new DbContextOptions<AppDbContext>());
    }

    [HttpGet("GetAllAddresses")]
    public async Task<ActionResult<List<Adresser>>> GetAllAddresses(bool onlyActive)
    {
        try
        {
            if (onlyActive)
            {
                var adresser = _dbContext.Adresser.Where(a => a.x_aktiv == true).OrderBy(a => a.betegnelse).ToList();
                return await Task.FromResult(Ok(adresser));
            }
            else
            {
                var adresser = _dbContext.Adresser.OrderBy(a => a.betegnelse).ToList();
                return await Task.FromResult(Ok(adresser));
            }
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetAllAddresses: {ex}");
            return NotFound("Fejlede under GetAllAddresses");
        }
    }

    [HttpGet("GetAddressById/{id}")]
    public async Task<ActionResult<Produkter?>> GetAddressById(string id)
    {
        try
        {
            var adresse = _dbContext.Adresser.FirstOrDefault(a => a.id == id);

            if (adresse is null) return NotFound("");
            return await Task.FromResult(Ok(adresse));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetAddressById: {ex}");
            return NotFound("Fejlede under GetAddressById");
        }
    }

    [HttpPost("ModifyAddress")]
    public async Task<ActionResult<bool>> ModifyAddress(Adresser adresse)
    {
        try
        {
            var dbAdresse = _dbContext.Adresser.FirstOrDefault(a => a.id == adresse.id);
            if (dbAdresse is null || dbAdresse.id != dbAdresse.id)
            {
                return await Task.FromResult(Ok(false));
            }

            dbAdresse.x_aktiv = adresse.x_aktiv;
            dbAdresse.x_område = adresse.x_område;
            dbAdresse.x_rute = adresse.x_rute;
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under ModifyAddress: {ex}");
            return NotFound("Fejlede under ModifyAddress");
        }
    }

    [HttpPost("ActivateAddress")]
    public async Task<ActionResult<bool>> ActivateAddress(string id, bool activate)
    {
        try
        {
            var dbAdresse = _dbContext.Adresser.FirstOrDefault(a => a.id == id);
            if (dbAdresse is null || dbAdresse.id != dbAdresse.id)
            {
                return await Task.FromResult(Ok(false));
            }

            dbAdresse.x_aktiv = activate;
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under ActivateAddress: {ex}");
            return NotFound("Fejlede under ActivateAddress");
        }
    }
}
