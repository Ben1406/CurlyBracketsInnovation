using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public ProductsController()
    {
        _dbContext = new AppDbContext(new DbContextOptions<AppDbContext>());
    }

    [HttpGet("GetAllProducts/{gruppenavn}")]
    public async Task<ActionResult<List<Produkter>>> GetAllProducts(string gruppenavn)
    {
        try
        {
            if (gruppenavn == "Alle")
            {
                var produkter = _dbContext.Produkter.Where(p => p.slettet == false).OrderBy(p => p.id).ToList();
                for (int p = 0; p < produkter.Count; p++)
                {
                    var ordreMængde = GetOrderQuantityByProductId(produkter[p].id ?? "");
                    produkter[p].ordreantal = ordreMængde.Antal;
                }
                return await Task.FromResult(Ok(produkter));
            }
            else
            {
                var produkter = _dbContext.Produkter.Where(p => p.slettet == false && p.gruppenavn == gruppenavn).OrderBy(p => p.id).ToList();
                for (int p = 0; p < produkter.Count; p++)
                {
                    var ordreMængde = GetOrderQuantityByProductId(produkter[p].id ?? "");
                    produkter[p].ordreantal = ordreMængde.Antal;
                }
                return await Task.FromResult(Ok(produkter));
            }
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetAllProducts: {ex}");
            return NotFound("Fejlede under GetAllProducts");
        }
    }

    [HttpGet("GetAllActiveProducts")]
    public async Task<ActionResult<List<Produkter>>> GetAllActiveProducts()
    {
        try
        {
            var produkter = _dbContext.Produkter.Where(p => p.slettet == false && p.aktiv == true).OrderBy(p => p.id).ToList();
            return await Task.FromResult(Ok(produkter));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetAllActiveProducts: {ex}");
            return NotFound("Fejlede under GetAllActiveProducts");
        }
    }

    [HttpGet("GetProductById/{id}")]
    public async Task<ActionResult<Produkter?>> GetProductById(string id)
    {
        try
        {
            var produkt = _dbContext.Produkter.FirstOrDefault(p => p.id == id);

            var ordreMængde = GetOrderQuantityByProductId(produkt?.id ?? "");
            produkt?.ordreantal = ordreMængde.Antal;

            if (produkt is null) return NotFound("");
            return await Task.FromResult(Ok(produkt));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetProductById: {ex}");
            return NotFound("Fejlede under GetProductById");
        }
    }

    [HttpPost("ModifyProduct")]
    public async Task<ActionResult<bool>> ModifyProduct(Produkter produkt)
    {
        try
        {
            var dbProdukt = _dbContext.Produkter.FirstOrDefault(p => p.id == produkt.id);
            if (dbProdukt is null || dbProdukt.id != produkt.id)
            {
                return await Task.FromResult(Ok(false));
            }

            dbProdukt.aktiv = produkt.aktiv;
            dbProdukt.udsolgt = produkt.udsolgt;
            dbProdukt.ikkefrigivet = produkt.ikkefrigivet;
            dbProdukt.gruppenavn = produkt.gruppenavn;
            dbProdukt.billedenavn = produkt.billedenavn;
            dbProdukt.beskrivelse = produkt.beskrivelse;
            dbProdukt.beskrivelse2 = produkt.beskrivelse2;
            dbProdukt.kortnavn = produkt.kortnavn;
            dbProdukt.normalprisperstyk = produkt.normalprisperstyk;
            dbProdukt.tilbudsprisperstyk = produkt.tilbudsprisperstyk;
            dbProdukt.tilbudminstyk = produkt.tilbudminstyk;
            dbProdukt.vægtperstyk = produkt.vægtperstyk;
            dbProdukt.slettet = produkt.slettet;
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under ModifyProduct: {ex}");
            return NotFound("Fejlede under ModifyProduct");
        }
    }

    [HttpPost("CreateProduct")]
    public async Task<ActionResult<bool>> CreateProduct(Produkter produkt)
    {
        try
        {
            var dbProdukt = _dbContext.Produkter.FirstOrDefault(p => p.id == produkt.id);
            if (dbProdukt is not null && dbProdukt.id == produkt.id)
            {
                return await Task.FromResult(Ok(false));
            }

            var nytProdukt = new Produkter
            {
                id = produkt.id,
                aktiv = produkt.aktiv,
                udsolgt = produkt.udsolgt,
                ikkefrigivet = produkt.ikkefrigivet,
                gruppenavn = produkt.gruppenavn,
                billedenavn = produkt.billedenavn,
                beskrivelse = produkt.beskrivelse,
                beskrivelse2 = produkt.beskrivelse2,
                kortnavn = produkt.kortnavn,
                normalprisperstyk = produkt.normalprisperstyk,
                tilbudsprisperstyk = produkt.tilbudsprisperstyk,
                tilbudminstyk = produkt.tilbudminstyk,
                vægtperstyk = produkt.vægtperstyk,
                slettet = produkt.slettet
            };

            _dbContext.Produkter.Add(nytProdukt);
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under CreateProduct: {ex}");
            return NotFound("Fejlede under CreateProduct");
        }
    }

    [HttpDelete("DeleteProductById")]
    public async Task<ActionResult<bool>> DeleteProductById(string id)
    {
        try
        {
            var dbProdukt = _dbContext.Produkter.FirstOrDefault(p => p.id == id);
            if (dbProdukt is null || dbProdukt.id != id)
            {
                return await Task.FromResult(Ok(false));
            }

            dbProdukt.slettet = true;
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under DeleteProductById: {ex}");
            return NotFound("Fejlede under DeleteProductById");
        }
    }

    private OrdreMængde GetOrderQuantityByProductId(string produktid)
    {
        var ordreMængder = (
        from o in _dbContext.Ordrer
        join ol in _dbContext.OrdreLinjer on o.ordreid equals ol.ordreid
            into olx from ol in olx.DefaultIfEmpty()
        where o.slettet == false && ol.produktid == produktid
        select new OrdreMængde
        {
            Antal = ol.antal
        })
        .ToList();

        var antal = 0;
        for (var m = 0; m < ordreMængder.Count; m++)
        {
            antal += ordreMængder[m].Antal ?? 0;
        }

        var ordreMængde = new OrdreMængde() { Antal = antal };
        return ordreMængde;
    }
}
