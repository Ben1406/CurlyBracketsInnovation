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

    [HttpGet("GetLastOrderlineId")]
    public async Task<ActionResult<OrdreLinjer>> GetLastOrderlineId(int ordreid)
    {
        try
        {
            var sidsteordrelinje = _dbContext.OrdreLinjer.Where(ol => ol.ordreid == ordreid).OrderByDescending(ol => ol.ordrelinjeid).FirstOrDefault();
            if (sidsteordrelinje is null) return new OrdreLinjer()
            {
                ordreid = ordreid,
                ordrelinjeid = 0,
                produktid = "",
                produktbeskrivelse = "",
                produktbeskrivelse2 = "",
                antal = 0,
                normalprisperstyk = 0,
                tilbudsprisperstyk = 0,
                tilbudminstyk = 0,
                totalpris = 0
            };
            return await Task.FromResult(Ok(sidsteordrelinje));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetLastOrderlineId: {ex}");
            return NotFound("Fejlede under GetLastOrderlineId");
        }
    }

    [HttpGet("GetOrderlineById")]
    public async Task<ActionResult<Ordrer?>> GetOrderlineById(int ordreid, int ordrelinjeid)
    {
        try
        {
            var ordrelinje = _dbContext.OrdreLinjer.FirstOrDefault(ol => ol.ordreid == ordreid && ol.ordrelinjeid == ordrelinjeid);

            if (ordrelinje is null) return NotFound("Ordrelinje med id blev ikke fundet.");
            return await Task.FromResult(Ok(ordrelinje));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetOrderlineById: {ex}");
            return NotFound("Fejlede under GetOrderlineById");
        }
    }

    [HttpGet("GetAllOrderLines/{ordreid}")]
    public async Task<ActionResult<List<OrdreLinjer>>> GetAllOrderLines(int ordreid)
    {
        try
        {
            var ordreLinjer = _dbContext.OrdreLinjer.Where(o => o.ordreid == ordreid).OrderBy(o => o.ordrelinjeid).ToList();
            if (ordreLinjer is null) return NotFound("Ordrelinjer blev ikke fundet.");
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
    public async Task<ActionResult<bool>> SetNewOrderLine(OrdreLinjer ordreLinje)
    {
        try
        {
            var dbOrdrelinje = _dbContext.OrdreLinjer.FirstOrDefault(ol => ol.ordreid == ordreLinje.ordreid && ol.produktid == ordreLinje.produktid);
            if (dbOrdrelinje is not null && dbOrdrelinje.ordreid == ordreLinje.ordreid && dbOrdrelinje.produktid == ordreLinje.produktid)
            {
                return NotFound("Kunne ikke indsætte ordrelinje.");
            }

            var nyOrdreLinje = new OrdreLinjer
            {
                ordreid = ordreLinje.ordreid,
                ordrelinjeid = ordreLinje.ordrelinjeid,
                produktid = ordreLinje.produktid,
                produktbeskrivelse = ordreLinje.produktbeskrivelse,
                produktbeskrivelse2 = ordreLinje.produktbeskrivelse2,
                antal = ordreLinje.antal,
                normalprisperstyk = ordreLinje.normalprisperstyk,
                tilbudsprisperstyk = ordreLinje.tilbudsprisperstyk,
                tilbudminstyk = ordreLinje.tilbudminstyk,
                totalpris = ordreLinje.totalpris
            };
            _dbContext.OrdreLinjer.Add(nyOrdreLinje);
            await _dbContext.SaveChangesAsync();

            var dbOrdre = _dbContext.Ordrer.FirstOrDefault(o => o.ordreid == ordreLinje.ordreid);
            if (dbOrdre is not null)
            {
                var sumTotalPris = _dbContext.OrdreLinjer.Where(ol => ol.ordreid == ordreLinje.ordreid).Sum(ol => ol.totalpris);
                dbOrdre.totalpris = sumTotalPris;
                await _dbContext.SaveChangesAsync();
            }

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
                return NotFound("Kunne ikke ændre ordren.");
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
            Log.Write($"Fejlede under ModifyOrder: {ex}");
            return NotFound("Fejlede under ModifyOrder");
        }
    }

    [HttpPost("ModifyOrderline")]
    public async Task<ActionResult<bool>> ModifyOrderline(OrdreLinjer ordrelinje)
    {
        try
        {
            var dbOrdrelinje = _dbContext.OrdreLinjer.FirstOrDefault(ol => ol.ordreid == ordrelinje.ordreid && ol.ordrelinjeid == ordrelinje.ordrelinjeid);
            if (dbOrdrelinje is null || dbOrdrelinje.ordreid != dbOrdrelinje.ordreid || dbOrdrelinje.ordrelinjeid != ordrelinje.ordrelinjeid)
            {
                return NotFound("Kunne ikke ændre ordrelinjen.");
            }

            dbOrdrelinje.produktid = ordrelinje.produktid;
            dbOrdrelinje.produktbeskrivelse = ordrelinje.produktbeskrivelse;
            dbOrdrelinje.produktbeskrivelse2 = ordrelinje.produktbeskrivelse2;
            dbOrdrelinje.antal = ordrelinje.antal;
            dbOrdrelinje.normalprisperstyk = ordrelinje.normalprisperstyk;
            dbOrdrelinje.tilbudsprisperstyk = ordrelinje.tilbudsprisperstyk;
            dbOrdrelinje.tilbudminstyk = ordrelinje.tilbudminstyk;
            dbOrdrelinje.totalpris = ordrelinje.totalpris;
            await _dbContext.SaveChangesAsync();

            var dbOrdre = _dbContext.Ordrer.FirstOrDefault(o => o.ordreid == ordrelinje.ordreid);
            if (dbOrdre is not null)
            {
                var sumTotalPris = _dbContext.OrdreLinjer.Where(ol => ol.ordreid == ordrelinje.ordreid).Sum(ol => ol.totalpris);
                dbOrdre.totalpris = sumTotalPris;
                await _dbContext.SaveChangesAsync();
            }

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under ModifyOrderline: {ex}");
            return NotFound("Fejlede under ModifyOrderline");
        }
    }

    [HttpDelete("DeleteOrderById")]
    public async Task<ActionResult<bool>> DeleteOrderById(int ordreid)
    {
        try
        {
            var dbOrdre = _dbContext.Ordrer.FirstOrDefault(o => o.ordreid == ordreid);
            if (dbOrdre is null || dbOrdre.ordreid != ordreid)
            {
                return NotFound("Kunne ikke slette ordren.");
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

    [HttpDelete("DeleteOrderlineById")]
    public async Task<ActionResult<bool>> DeleteOrderlineById(int ordreid, int ordrelinjeid)
    {
        try
        {
            var dbOrdrelinje = _dbContext.OrdreLinjer.FirstOrDefault(ol => ol.ordreid == ordreid && ol.ordrelinjeid == ordrelinjeid);
            if (dbOrdrelinje is null || dbOrdrelinje.ordreid != ordreid || dbOrdrelinje.ordrelinjeid != ordrelinjeid)
            {
                return NotFound("Kunne ikke slette ordrelinjen.");
            }
            _dbContext.Remove(dbOrdrelinje);
            await _dbContext.SaveChangesAsync();

            var dbOrdre = _dbContext.Ordrer.FirstOrDefault(o => o.ordreid == ordreid);
            if (dbOrdre is not null)
            {
                var sumTotalPris = _dbContext.OrdreLinjer.Where(ol => ol.ordreid == ordreid).Sum(ol => ol.totalpris);
                dbOrdre.totalpris = sumTotalPris;
                await _dbContext.SaveChangesAsync();
            }

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under DeleteOrderById: {ex}");
            return NotFound("Fejlede under DeleteOrderById");
        }
    }
}
