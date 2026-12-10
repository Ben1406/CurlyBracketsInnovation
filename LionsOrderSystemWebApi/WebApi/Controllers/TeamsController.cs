using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TeamsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public TeamsController()
    {
        _dbContext = new AppDbContext(new DbContextOptions<AppDbContext>());
    }

    [HttpGet("GetAllTeams")]
    public async Task<ActionResult<List<Hold>>> GetAllTeams()
    {
        try
        {
            var hold = _dbContext.Hold.OrderBy(h => h.id).ToList();
            return await Task.FromResult(Ok(hold));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetAllTeams: {ex}");
            return NotFound("Fejlede under GetAllTeams");
        }
    }

    [HttpGet("GetTeamById/{id}")]
    public async Task<ActionResult<Produkter?>> GetTeamById(int id)
    {
        try
        {
            var hold = _dbContext.Hold.FirstOrDefault(h => h.id == id);

            if (hold is null) return NotFound("");
            return await Task.FromResult(Ok(hold));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetTeamById: {ex}");
            return NotFound("Fejlede under GetTeamById");
        }
    }

    [HttpPost("ModifyTeam")]
    public async Task<ActionResult<bool>> ModifyTeam(Hold hold)
    {
        try
        {
            var dbHold = _dbContext.Hold.FirstOrDefault(h => h.id == hold.id);
            if (dbHold is null || dbHold.id != hold.id)
            {
                return await Task.FromResult(Ok(false));
            }

            dbHold.chauffør = hold.chauffør;
            dbHold.telefon = hold.telefon;
            dbHold.last = hold.last;
            dbHold.hjælpere = hold.hjælpere;
            dbHold.rute_a = hold.rute_a;
            dbHold.rute_b = hold.rute_b;
            dbHold.rute_c = hold.rute_c;
            dbHold.rute_d = hold.rute_d;
            dbHold.rute_e = hold.rute_e;
            dbHold.rute_f = hold.rute_f;
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under ModifyTeam: {ex}");
            return NotFound("Fejlede under ModifyTeam");
        }
    }

    [HttpPost("CreateTeam")]
    public async Task<ActionResult<bool>> CreateTeam(Hold hold)
    {
        try
        {
            var dbHold = _dbContext.Hold.FirstOrDefault(p => p.id == hold.id);
            if (dbHold is not null && dbHold.id == hold.id)
            {
                return await Task.FromResult(Ok(false));
            }

            var nytHold = new Hold
            {
                id = hold.id,
                chauffør = hold.chauffør,
                telefon = hold.telefon,
                last = hold.last,
                hjælpere = hold.hjælpere,
                rute_a = hold.rute_a,
                rute_b = hold.rute_b,
                rute_c = hold.rute_c,
                rute_d = hold.rute_d,
                rute_e = hold.rute_e,
                rute_f = hold.rute_f
            };

            _dbContext.Hold.Add(nytHold);
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under CreateTeam: {ex}");
            return NotFound("Fejlede under CreateTeam");
        }
    }

    [HttpDelete("DeleteTeamById")]
    public async Task<ActionResult<bool>> DeleteTeamById(int id)
    {
        try
        {
            var dbHold = _dbContext.Hold.FirstOrDefault(h => h.id == id);
            if (dbHold is null || dbHold.id != id)
            {
                return await Task.FromResult(Ok(false));
            }

            _dbContext.Remove(dbHold);
            await _dbContext.SaveChangesAsync();

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under DeleteTeamById: {ex}");
            return NotFound("Fejlede under DeleteTeamById");
        }
    }

    [HttpGet("GetAreaPlan")]
    public async Task<ActionResult<AreaPlan>> GetAreaPlan()
    {
        try
        {
            var areaPlan = new List<AreaPlan>();

            var produktid1 = "";
            var produktnavn1 = "";
            var produktantaltotal1 = 0;
            var produktid2 = "";
            var produktnavn2 = "";
            var produktantaltotal2 = 0;
            var produktid3 = "";
            var produktnavn3 = "";
            var produktantaltotal3 = 0;
            var produktid4 = "";
            var produktnavn4 = "";
            var produktantaltotal4 = 0;
            var produktid5 = "";
            var produktnavn5 = "";
            var produktantaltotal5 = 0;
            var produktid6 = "";
            var produktnavn6 = "";
            var produktantaltotal6 = 0;
            var produktid7 = "";
            var produktnavn7 = "";
            var produktantaltotal7 = 0;
            var produktid8 = "";
            var produktnavn8 = "";
            var produktantaltotal8 = 0;
            var produktid9 = "";
            var produktnavn9 = "";
            var produktantaltotal9 = 0;

            var totalantal = 0;
            var totalvægt = 0;

            // Hent alle ordrer som ikke er slettet
            // ... som knyttes sammen med 'OrdreLinjer' + 'Produkter' + 'Adresser'
            var ordrer = await (
                from o in _dbContext.Ordrer
                join ol in _dbContext.OrdreLinjer on o.ordreid equals ol.ordreid
                    into olx from ol in olx.DefaultIfEmpty()
                join p in _dbContext.Produkter on ol.produktid equals p.id
                    into px from p in px.DefaultIfEmpty()
                join a in _dbContext.Adresser on o.adresse equals a.betegnelse
                    into ax from a in ax.DefaultIfEmpty()
                where o.slettet == false
                select new AreaPlanTemp
                {
                    område = o.leveringsmetode == "henter-selv" ? 0 : (a.x_område ?? 999),
                    rute = o.leveringsmetode == "henter-selv" ? "0,1" : (a.x_rute ?? "999,9"),
                    vejnavn = o.leveringsmetode == "henter-selv" ? "Nr. Bjertvej" : (a.vejnavn ?? "Nr. Bjertvej"),
                    produktid = ol.produktid,
                    produktnavn = p.kortnavn,
                    produktvægt = p.vægtperstyk,
                    ordreantal = ol.antal,
                    ordrevægt = ol.antal * p.vægtperstyk
                }
            )
            .ToListAsync();

            // Hent unikke områder på alle adresser
            var områder = await _dbContext.Adresser
                .Select(a => a.x_område)
                .Distinct()
                .OrderBy(x_område => x_område)
                .ToListAsync();

            // Generer Områdeplan
            for (var o = 0; o < områder.Count; o++)
            {
                var område = (områder[o] ?? 999);

                var produktantal1 = 0;
                var produktantal2 = 0;
                var produktantal3 = 0;
                var produktantal4 = 0;
                var produktantal5 = 0;
                var produktantal6 = 0;
                var produktantal7 = 0;
                var produktantal8 = 0;
                var produktantal9 = 0;

                // Find unikke vejnavne i de unikke områder
                var vejnavne = ordrer
                    .Where(a => a.område == område)
                    .Select(a => new { a.vejnavn, a.rute })
                    .Distinct()
                    .Select(a => new Roads { vejnavn = a.vejnavn, rute = a.rute })
                    .OrderBy(v => v.vejnavn)
                    .ToList();

                // Samle data på de unikke vejnavne
                for (var v = 0; v < vejnavne.Count; v++)
                {
                    var samletantal = ordrer.Where(o => o.vejnavn == vejnavne[v].vejnavn).Sum(o => o.ordreantal);
                    var samletvægt = ordrer.Where(o => o.vejnavn == vejnavne[v].vejnavn).Sum(o => o.ordrevægt);

                    for (var ol = 0; ol < ordrer.Count; ol++)
                    {
                        if (ordrer[ol].vejnavn == vejnavne[v].vejnavn)
                        {
                            if (produktid1 == "" || produktid1 == ordrer[ol].produktid)
                            {
                                produktid1 = ordrer[ol].produktid;
                                produktnavn1 = ordrer[ol].produktnavn;
                                produktantal1 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal1 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid2 == "" || produktid2 == ordrer[ol].produktid)
                            {
                                produktid2 = ordrer[ol].produktid;
                                produktnavn2 = ordrer[ol].produktnavn;
                                produktantal2 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal2 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid3 == "" || produktid3 == ordrer[ol].produktid)
                            {
                                produktid3 = ordrer[ol].produktid;
                                produktnavn3 = ordrer[ol].produktnavn;
                                produktantal3 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal3 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid4 == "" || produktid4 == ordrer[ol].produktid)
                            {
                                produktid4 = ordrer[ol].produktid;
                                produktnavn4 = ordrer[ol].produktnavn;
                                produktantal4 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal4 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid5 == "" || produktid5 == ordrer[ol].produktid)
                            {
                                produktid5 = ordrer[ol].produktid;
                                produktnavn5 = ordrer[ol].produktnavn;
                                produktantal5 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal5 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid6 == "" || produktid6 == ordrer[ol].produktid)
                            {
                                produktid6 = ordrer[ol].produktid;
                                produktnavn6 = ordrer[ol].produktnavn;
                                produktantal6 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal6 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid7 == "" || produktid7 == ordrer[ol].produktid)
                            {
                                produktid7 = ordrer[ol].produktid;
                                produktnavn7 = ordrer[ol].produktnavn;
                                produktantal7 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal7 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid8 == "" || produktid8 == ordrer[ol].produktid)
                            {
                                produktid8 = ordrer[ol].produktid;
                                produktnavn8 = ordrer[ol].produktnavn;
                                produktantal8 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal8 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid9 == "" || produktid9 == ordrer[ol].produktid)
                            {
                                produktid9 = ordrer[ol].produktid;
                                produktnavn9 = ordrer[ol].produktnavn;
                                produktantal9 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal9 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                        }
                    }

                    var plan = new AreaPlan()
                    {
                        område = område,
                        rute = vejnavne[v].rute,
                        vejnavn = vejnavne[v].vejnavn,
                        samletantal = samletantal,
                        samletvægt = samletvægt,
                        produktantal1 = produktantal1,
                        produktantal2 = produktantal2,
                        produktantal3 = produktantal3,
                        produktantal4 = produktantal4,
                        produktantal5 = produktantal5,
                        produktantal6 = produktantal6,
                        produktantal7 = produktantal7,
                        produktantal8 = produktantal8,
                        produktantal9 = produktantal9
                    };
                    areaPlan.Add(plan);
                }
            }

            var total = new AreaPlan()
            {
                samletantal = totalantal,
                samletvægt = totalvægt,
                produktantal1 = produktantaltotal1,
                produktantal2 = produktantaltotal2,
                produktantal3 = produktantaltotal3,
                produktantal4 = produktantaltotal4,
                produktantal5 = produktantaltotal5,
                produktantal6 = produktantaltotal6,
                produktantal7 = produktantaltotal7,
                produktantal8 = produktantaltotal8,
                produktantal9 = produktantaltotal9
            };
            areaPlan.Add(total);

            var hold = _dbContext.Hold.ToList();

            // Find og sæt holdene
            for (int a = 0; a < areaPlan.Count; a++)
            {
                areaPlan[a].produktid1 = produktid1;
                areaPlan[a].produktnavn1 = produktnavn1;
                areaPlan[a].produktid2 = produktid2;
                areaPlan[a].produktnavn2 = produktnavn2;
                areaPlan[a].produktid3 = produktid3;
                areaPlan[a].produktnavn3 = produktnavn3;
                areaPlan[a].produktid4 = produktid4;
                areaPlan[a].produktnavn4 = produktnavn4;
                areaPlan[a].produktid5 = produktid5;
                areaPlan[a].produktnavn5 = produktnavn5;
                areaPlan[a].produktid6 = produktid6;
                areaPlan[a].produktnavn6 = produktnavn6;
                areaPlan[a].produktid7 = produktid7;
                areaPlan[a].produktnavn7 = produktnavn7;
                areaPlan[a].produktid8 = produktid8;
                areaPlan[a].produktnavn8 = produktnavn8;
                areaPlan[a].produktid9 = produktid9;
                areaPlan[a].produktnavn9 = produktnavn9;

                for (int h = 0; h < hold.Count; h++)
                {
                    if (hold[h].rute_a == areaPlan[a].rute)
                    {
                        areaPlan[a].chauffør = hold[h].chauffør;
                        areaPlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_b == areaPlan[a].rute)
                    {
                        areaPlan[a].chauffør = hold[h].chauffør;
                        areaPlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_c == areaPlan[a].rute)
                    {
                        areaPlan[a].chauffør = hold[h].chauffør;
                        areaPlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_d == areaPlan[a].rute)
                    {
                        areaPlan[a].chauffør = hold[h].chauffør;
                        areaPlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_e == areaPlan[a].rute)
                    {
                        areaPlan[a].chauffør = hold[h].chauffør;
                        areaPlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_f == areaPlan[a].rute)
                    {
                        areaPlan[a].chauffør = hold[h].chauffør;
                        areaPlan[a].hjælpere = hold[h].hjælpere;
                    }
                }
            }

            var sortedAreaPlan = areaPlan
                .OrderBy(o => o.område)
                .ThenBy(o => o.vejnavn)
                .ToList();

            return await Task.FromResult(Ok(sortedAreaPlan));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetTeamById: {ex}");
            return NotFound("Fejlede under GetTeamById");
        }
    }
}
