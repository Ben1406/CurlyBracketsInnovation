using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public OrdersController()
    {
        _dbContext = new AppDbContext(new DbContextOptions<AppDbContext>());
    }

    [HttpGet("GetAllOrders")]
    public async Task<ActionResult<List<Ordrer>>> GetAllOrders(bool onlyNotPayed)
    {
        try
        {
            if (onlyNotPayed)
            {
                var ordrer = _dbContext.Ordrer.Where(o => o.slettet == false && o.betalingsdato == null).OrderBy(o => o.ordreid).ToList();
                return await Task.FromResult(Ok(ordrer));
            }
            else
            {
                var ordrer = _dbContext.Ordrer.Where(o => o.slettet == false).OrderBy(o => o.ordreid).ToList();
                return await Task.FromResult(Ok(ordrer));
            }
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetAllOrders: {ex}");
            return NotFound("Fejlede under GetAllOrders");
        }
    }

    [HttpGet("GetOrderById/{ordreid}")]
    public async Task<ActionResult<Ordrer?>> GetOrderById(int ordreid)
    {
        try
        {
            var ordre = _dbContext.Ordrer.FirstOrDefault(o => o.ordreid == ordreid);

            if (ordre is null) return NotFound("Ordre med id blev ikke fundet.");
            return await Task.FromResult(Ok(ordre));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetOrderById: {ex}");
            return NotFound("Fejlede under GetOrderById");
        }
    }

    [HttpGet("GetLastOrderId")]
    public async Task<ActionResult<Ordrer>> GetLastOrderId()
    {
        try
        {
            var sidsteordre = _dbContext.Ordrer.OrderByDescending(o => o.ordreid).FirstOrDefault();
            if (sidsteordre is null) return new Ordrer()
            {
                ordreid = 0,
                navn = "",
                adresse = "",
                telefon = "",
                mail = "",
                leveringsmetode = "",
                totalpris = 0,
                betalingsmetode = "",
                note = "",
                slettet = false
            };
            return await Task.FromResult(Ok(sidsteordre));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetLastOrderId: {ex}");
            return NotFound("Fejlede under GetLastOrderId");
        }
    }

    [HttpGet("GetAllOrderLines/{ordreid}")]
    public async Task<ActionResult<List<OrdreLinjer>>> GetAllOrderLines(int ordreid)
    {
        try
        {
            var ordreLinjer = _dbContext.OrdreLinjer.Where(o => o.ordreid == ordreid).OrderBy(o => o.ordrelinjeid).ToList();
            if (ordreLinjer is null) return NotFound("Ordrelinjer med ordreid blev ikke fundet.");
            return await Task.FromResult(Ok(ordreLinjer));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetAllOrderLines: {ex}");
            return NotFound("Fejlede under GetAllOrderLines");
        }
    }

    [HttpPost("SetNewOrder")]
    public async Task<ActionResult<bool>> SetNewOrder(Ordrer ordrer)
    {
        try
        {
            var nyOrdrer = new Ordrer
            {
                ordreid = ordrer.ordreid,
                bestillingsdato = DateTime.Now.Date,
                navn = ordrer.navn,
                adresse = ordrer.adresse,
                telefon = ordrer.telefon,
                mail = ordrer.mail,
                leveringsmetode = ordrer.leveringsmetode,
                totalpris = ordrer.totalpris,
                betalingsmetode = ordrer.betalingsmetode,
                note = ordrer.note,
                slettet = ordrer.slettet
            };

            _dbContext.Ordrer.Add(nyOrdrer);
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under SetNewOrder: {ex}");
            return NotFound("Fejlede under SetNewOrder");
        }
    }

    [HttpPost("SetNewOrderLine")]
    public async Task<ActionResult<bool>> SetNewOrderLine(OrdreLinjer ordreLinjer)
    {
        try
        {
            var nyOrdreLinje = new OrdreLinjer
            {
                ordreid = ordreLinjer.ordreid,
                ordrelinjeid = ordreLinjer.ordrelinjeid,
                produktid = ordreLinjer.produktid,
                produktbeskrivelse = ordreLinjer.produktbeskrivelse,
                produktbeskrivelse2 = ordreLinjer.produktbeskrivelse2,
                antal = ordreLinjer.antal,
                normalprisperstyk = ordreLinjer.normalprisperstyk,
                tilbudsprisperstyk = ordreLinjer.tilbudsprisperstyk,
                tilbudminstyk = ordreLinjer.tilbudminstyk,
                totalpris = ordreLinjer.totalpris
            };

            _dbContext.OrdreLinjer.Add(nyOrdreLinje);
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under SetNewOrderLine: {ex}");
            return NotFound("Fejlede under SetNewOrderLine");
        }
    }

    [HttpPost("ModifyOrder")]
    public async Task<ActionResult<bool>> ModifyOrder(Ordrer ordre)
    {
        try
        {
            var dbOrdre = _dbContext.Ordrer.FirstOrDefault(o => o.ordreid == ordre.ordreid);
            if (dbOrdre is null || dbOrdre.ordreid != ordre.ordreid)
            {
                return await Task.FromResult(Ok(false));
            }

            dbOrdre.bestillingsdato = ordre.bestillingsdato;
            dbOrdre.betalingsdato = ordre.betalingsdato;
            dbOrdre.navn = ordre.navn;
            dbOrdre.adresse = ordre.adresse;
            dbOrdre.telefon = ordre.telefon;
            dbOrdre.mail = ordre.mail;
            dbOrdre.leveringsmetode = ordre.leveringsmetode;
            dbOrdre.betalingsmetode = ordre.betalingsmetode;
            dbOrdre.note = ordre.note;
            dbOrdre.totalpris = ordre.totalpris;
            dbOrdre.slettet = ordre.slettet;
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under ModifyProduct: {ex}");
            return NotFound("Fejlede under ModifyProduct");
        }
    }

    [HttpDelete("DeleteOrderById")]
    public async Task<ActionResult<bool>> DeleteOrderById(int id)
    {
        try
        {
            var dbOrdre = _dbContext.Ordrer.FirstOrDefault(o => o.ordreid == id);
            if (dbOrdre is null || dbOrdre.ordreid != id)
            {
                return await Task.FromResult(Ok(false));
            }

            dbOrdre.slettet = true;
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under DeleteOrderById: {ex}");
            return NotFound("Fejlede under DeleteOrderById");
        }
    }
}
