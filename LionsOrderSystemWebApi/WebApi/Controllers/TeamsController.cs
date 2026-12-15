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
            for (var h = 0; h < hold.Count; h++)
            {
                var ordrer = await (
                    from o in _dbContext.Ordrer
                    join ol in _dbContext.OrdreLinjer on o.ordreid equals ol.ordreid
                        into olx from ol in olx.DefaultIfEmpty()
                    join p in _dbContext.Produkter on ol.produktid equals p.id
                        into px from p in px.DefaultIfEmpty()
                    join a in _dbContext.Adresser on o.adresse equals a.betegnelse
                        into ax from a in ax.DefaultIfEmpty()
                    where o.slettet == false && (
                        (o.leveringsmetode == "henter-selv" ? "0,1" : (a.x_rute ?? "999,9")) == hold[h].rute_a ||
                        (o.leveringsmetode == "henter-selv" ? "0,1" : (a.x_rute ?? "999,9")) == hold[h].rute_b ||
                        (o.leveringsmetode == "henter-selv" ? "0,1" : (a.x_rute ?? "999,9")) == hold[h].rute_c ||
                        (o.leveringsmetode == "henter-selv" ? "0,1" : (a.x_rute ?? "999,9")) == hold[h].rute_d ||
                        (o.leveringsmetode == "henter-selv" ? "0,1" : (a.x_rute ?? "999,9")) == hold[h].rute_e ||
                        (o.leveringsmetode == "henter-selv" ? "0,1" : (a.x_rute ?? "999,9")) == hold[h].rute_f)
                    select new OrdreMængde
                    {
                        Antal = ol.antal,
                        Vægt = ol.antal * p.vægtperstyk
                    }
                )
                .ToListAsync();

                var ordreantal = 0;
                var ordrevægt = 0;

                for (var o = 0; o < ordrer.Count; o++)
                {
                    ordreantal += ordrer[o].Antal ?? 0;
                    ordrevægt += ordrer[o].Vægt ?? 0;
                }

                hold[h].ordrevægt = ordrevægt;
            }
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
    public async Task<ActionResult<OmrådePlan>> GetAreaPlan()
    {
        try
        {
            var områdePlan = new List<OmrådePlan>();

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
                select new OmrådePlanTemp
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
            .OrderBy(ol => ol.produktid)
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
                var veje_ruter = ordrer
                    .Where(a => a.område == område)
                    .Select(a => new { a.vejnavn, a.rute })
                    .Distinct()
                    .Select(a => new Roads { vejnavn = a.vejnavn, rute = a.rute })
                    .OrderBy(v => v.vejnavn)
                    .ToList();

                var produktnumrer = ordrer
                    .Select(pn => pn.produktid)
                    .Distinct()
                    .OrderBy(produktid => produktid)
                    .ToList();

                for (var pn = 0; pn < produktnumrer.Count; pn++)
                {
                    if (produktid1 == "" || produktid1 == produktnumrer[pn])
                    {
                        produktid1 = produktnumrer[pn];
                    }
                    else if (produktid2 == "" || produktid2 == produktnumrer[pn])
                    {
                        produktid2 = produktnumrer[pn];
                    }
                    else if (produktid3 == "" || produktid3 == produktnumrer[pn])
                    {
                        produktid3 = produktnumrer[pn];
                    }
                    else if (produktid4 == "" || produktid4 == produktnumrer[pn])
                    {
                        produktid4 = produktnumrer[pn];
                    }
                    else if (produktid5 == "" || produktid5 == produktnumrer[pn])
                    {
                        produktid5 = produktnumrer[pn];
                    }
                    else if (produktid6 == "" || produktid6 == produktnumrer[pn])
                    {
                        produktid6 = produktnumrer[pn];
                    }
                    else if (produktid7 == "" || produktid7 == produktnumrer[pn])
                    {
                        produktid7 = produktnumrer[pn];
                    }
                    else if (produktid8 == "" || produktid8 == produktnumrer[pn])
                    {
                        produktid8 = produktnumrer[pn];
                    }
                    else if (produktid9 == "" || produktid9 == produktnumrer[pn])
                    {
                        produktid9 = produktnumrer[pn];
                    }
                }

                // Samle data på de unikke vejnavne
                for (var v = 0; v < veje_ruter.Count; v++)
                {
                    var samletantal = ordrer.Where(o => o.vejnavn == veje_ruter[v].vejnavn && o.rute == veje_ruter[v].rute).Sum(o => o.ordreantal);
                    var samletvægt = ordrer.Where(o => o.vejnavn == veje_ruter[v].vejnavn && o.rute == veje_ruter[v].rute).Sum(o => o.ordrevægt);

                    for (var ol = 0; ol < ordrer.Count; ol++)
                    {
                        if (ordrer[ol].vejnavn == veje_ruter[v].vejnavn && ordrer[ol].rute == veje_ruter[v].rute)
                        {
                            if (produktid1 == ordrer[ol].produktid)
                            {
                                produktnavn1 = ordrer[ol].produktnavn;
                                produktantal1 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal1 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid2 == ordrer[ol].produktid)
                            {
                                produktnavn2 = ordrer[ol].produktnavn;
                                produktantal2 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal2 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid3 == ordrer[ol].produktid)
                            {
                                produktnavn3 = ordrer[ol].produktnavn;
                                produktantal3 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal3 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid4 == ordrer[ol].produktid)
                            {
                                produktnavn4 = ordrer[ol].produktnavn;
                                produktantal4 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal4 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid5 == ordrer[ol].produktid)
                            {
                                produktnavn5 = ordrer[ol].produktnavn;
                                produktantal5 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal5 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid6 == ordrer[ol].produktid)
                            {
                                produktnavn6 = ordrer[ol].produktnavn;
                                produktantal6 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal6 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid7 == ordrer[ol].produktid)
                            {
                                produktnavn7 = ordrer[ol].produktnavn;
                                produktantal7 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal7 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid8 == ordrer[ol].produktid)
                            {
                                produktnavn8 = ordrer[ol].produktnavn;
                                produktantal8 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal8 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                            else if (produktid9 == ordrer[ol].produktid)
                            {
                                produktnavn9 = ordrer[ol].produktnavn;
                                produktantal9 += ordrer[ol].ordreantal ?? 0;
                                produktantaltotal9 += ordrer[ol].ordreantal ?? 0;
                                totalantal += ordrer[ol].ordreantal ?? 0;
                                totalvægt += ordrer[ol].ordrevægt ?? 0;
                            }
                        }
                    }

                    var plan = new OmrådePlan()
                    {
                        område = område,
                        rute = veje_ruter[v].rute,
                        vejnavn = veje_ruter[v].vejnavn,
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
                    områdePlan.Add(plan);
                }
            }

            var total = new OmrådePlan()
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
            områdePlan.Add(total);

            var hold = _dbContext.Hold.ToList();

            // Find og sæt holdene
            for (var a = 0; a < områdePlan.Count; a++)
            {
                områdePlan[a].produktid1 = produktid1;
                områdePlan[a].produktnavn1 = produktnavn1;
                områdePlan[a].produktid2 = produktid2;
                områdePlan[a].produktnavn2 = produktnavn2;
                områdePlan[a].produktid3 = produktid3;
                områdePlan[a].produktnavn3 = produktnavn3;
                områdePlan[a].produktid4 = produktid4;
                områdePlan[a].produktnavn4 = produktnavn4;
                områdePlan[a].produktid5 = produktid5;
                områdePlan[a].produktnavn5 = produktnavn5;
                områdePlan[a].produktid6 = produktid6;
                områdePlan[a].produktnavn6 = produktnavn6;
                områdePlan[a].produktid7 = produktid7;
                områdePlan[a].produktnavn7 = produktnavn7;
                områdePlan[a].produktid8 = produktid8;
                områdePlan[a].produktnavn8 = produktnavn8;
                områdePlan[a].produktid9 = produktid9;
                områdePlan[a].produktnavn9 = produktnavn9;

                for (var h = 0; h < hold.Count; h++)
                {
                    if (hold[h].rute_a == områdePlan[a].rute)
                    {
                        områdePlan[a].chauffør = hold[h].chauffør;
                        områdePlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_b == områdePlan[a].rute)
                    {
                        områdePlan[a].chauffør = hold[h].chauffør;
                        områdePlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_c == områdePlan[a].rute)
                    {
                        områdePlan[a].chauffør = hold[h].chauffør;
                        områdePlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_d == områdePlan[a].rute)
                    {
                        områdePlan[a].chauffør = hold[h].chauffør;
                        områdePlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_e == områdePlan[a].rute)
                    {
                        områdePlan[a].chauffør = hold[h].chauffør;
                        områdePlan[a].hjælpere = hold[h].hjælpere;
                    }
                    if (hold[h].rute_f == områdePlan[a].rute)
                    {
                        områdePlan[a].chauffør = hold[h].chauffør;
                        områdePlan[a].hjælpere = hold[h].hjælpere;
                    }
                }
            }

            var sorteretOmrådePlan = områdePlan
                .OrderBy(o => o.område)
                .ThenBy(o => o.vejnavn)
                .ToList();

            return await Task.FromResult(Ok(sorteretOmrådePlan));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetTeamById: {ex}");
            return NotFound("Fejlede under GetTeamById");
        }
    }

    [HttpGet("DrivePlan")]
    public async Task<ActionResult<List<Sedler>>> DrivePlan()
    {
        try
        {
            var sedler = new List<Sedler>();

            var produktid1 = "";
            var produktnavn1 = "";
            var produktantal1 = 0;
            var produktvægt1 = 0;
            var produktid2 = "";
            var produktnavn2 = "";
            var produktantal2 = 0;
            var produktvægt2 = 0;
            var produktid3 = "";
            var produktnavn3 = "";
            var produktantal3 = 0;
            var produktvægt3 = 0;
            var produktid4 = "";
            var produktnavn4 = "";
            var produktantal4 = 0;
            var produktvægt4 = 0;
            var produktid5 = "";
            var produktnavn5 = "";
            var produktantal5 = 0;
            var produktvægt5 = 0;
            var produktid6 = "";
            var produktnavn6 = "";
            var produktantal6 = 0;
            var produktvægt6 = 0;
            var produktid7 = "";
            var produktnavn7 = "";
            var produktantal7 = 0;
            var produktvægt7 = 0;
            var produktid8 = "";
            var produktnavn8 = "";
            var produktantal8 = 0;
            var produktvægt8 = 0;
            var produktid9 = "";
            var produktnavn9 = "";
            var produktantal9 = 0;
            var produktvægt9 = 0;

            var side = 0;
            var lastetVægt = 0;
            var lastetAntal = 0;
            var senesteOrdreId = -1;
            var senesteRute = "X";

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
                select new SedlerTemp
                {
                    ordreid = o.ordreid,
                    ordrelinjeid = ol.ordrelinjeid,
                    navn = o.navn,
                    vejnavn = o.leveringsmetode == "henter-selv" ? "Nr. Bjertvej" : (a.vejnavn ?? "Nr. Bjertvej"),
                    husnr = o.leveringsmetode == "henter-selv" ? "22" : (a.husnr ?? "22"),
                    område = o.leveringsmetode == "henter-selv" ? 0 : (a.x_område ?? 999),
                    rute = o.leveringsmetode == "henter-selv" ? "0,1" : (a.x_rute ?? "999,9"),
                    leveringsmetode = o.leveringsmetode,
                    note = o.note,
                    produktid = ol.produktid,
                    produktnavn = p.kortnavn,
                    produktvægt = p.vægtperstyk,
                    ordreantal = ol.antal,
                    ordrevægt = ol.antal * p.vægtperstyk
                }
            )
            .OrderBy(ol => ol.produktid)
            .ToListAsync();

            var ordrenumrer = ordrer
                .Select(on => on.ordreid)
                .Distinct()
                .OrderBy(ordreid => ordreid)
                .ToList();

            var produktnumrer = ordrer
                .Select(pn => pn.produktid)
                .Distinct()
                .OrderBy(produktid => produktid)
                .ToList();

            for (var pn = 0; pn < produktnumrer.Count; pn++)
            {
                if (produktid1 == "" || produktid1 == produktnumrer[pn])
                {
                    produktid1 = produktnumrer[pn];
                }
                else if (produktid2 == "" || produktid2 == produktnumrer[pn])
                {
                    produktid2 = produktnumrer[pn];
                }
                else if (produktid3 == "" || produktid3 == produktnumrer[pn])
                {
                    produktid3 = produktnumrer[pn];
                }
                else if (produktid4 == "" || produktid4 == produktnumrer[pn])
                {
                    produktid4 = produktnumrer[pn];
                }
                else if (produktid5 == "" || produktid5 == produktnumrer[pn])
                {
                    produktid5 = produktnumrer[pn];
                }
                else if (produktid6 == "" || produktid6 == produktnumrer[pn])
                {
                    produktid6 = produktnumrer[pn];
                }
                else if (produktid7 == "" || produktid7 == produktnumrer[pn])
                {
                    produktid7 = produktnumrer[pn];
                }
                else if (produktid8 == "" || produktid8 == produktnumrer[pn])
                {
                    produktid8 = produktnumrer[pn];
                }
                else if (produktid9 == "" || produktid9 == produktnumrer[pn])
                {
                    produktid9 = produktnumrer[pn];
                }
            }

            // Generer Sedler
            for (var on = 0; on < ordrenumrer.Count; on++)
            {
                var ordreid = ordrenumrer[on];
            
                if (ordreid != senesteOrdreId)
                {
                    senesteOrdreId = ordreid;
                    produktantal1 = 0;
                    produktvægt1 = 0;
                    produktantal2 = 0;
                    produktvægt2 = 0;
                    produktantal3 = 0;
                    produktvægt3 = 0;
                    produktantal4 = 0;
                    produktvægt4 = 0;
                    produktantal5 = 0;
                    produktvægt5 = 0;
                    produktantal6 = 0;
                    produktvægt6 = 0;
                    produktantal7 = 0;
                    produktvægt7 = 0;
                    produktantal8 = 0;
                    produktvægt8 = 0;
                    produktantal9 = 0;
                    produktvægt9 = 0;
                }
            
                var seddel = new Sedler() { ordreid = ordreid };
            
                var ordrelinjer = ordrer
                    .Where(ol => ol.ordreid == ordreid)
                    .OrderBy(ol => ol.produktid)
                    .ToList();
            
                for (var ol = 0; ol < ordrelinjer.Count; ol++)
                {
                    seddel.område = ordrelinjer[ol].område;
                    seddel.rute = ordrelinjer[ol].rute;
                    seddel.navn = ordrelinjer[ol].navn;
                    seddel.vejnavn = ordrelinjer[ol].vejnavn;
                    seddel.husnr = ordrelinjer[ol].husnr;
                    seddel.leveringsmetode = ordrelinjer[ol].leveringsmetode;
                    seddel.note = ordrelinjer[ol].note;
            
                    if (produktid1 == ordrelinjer[ol].produktid)
                    {
                        produktnavn1 = ordrelinjer[ol].produktnavn;
                        produktantal1 += ordrelinjer[ol].ordreantal ?? 0;
                        produktvægt1 += ordrelinjer[ol].ordrevægt ?? 0;
                    }
                    else if (produktid2 == ordrelinjer[ol].produktid)
                    {
                        produktnavn2 = ordrelinjer[ol].produktnavn;
                        produktantal2 += ordrelinjer[ol].ordreantal ?? 0;
                        produktvægt2 += ordrelinjer[ol].ordrevægt ?? 0;
                    }
                    else if (produktid3 == ordrelinjer[ol].produktid)
                    {
                        produktnavn3 = ordrelinjer[ol].produktnavn;
                        produktantal3 += ordrelinjer[ol].ordreantal ?? 0;
                        produktvægt3 += ordrelinjer[ol].ordrevægt ?? 0;
                    }
                    else if (produktid4 == ordrelinjer[ol].produktid)
                    {
                        produktnavn4 = ordrelinjer[ol].produktnavn;
                        produktantal4 += ordrelinjer[ol].ordreantal ?? 0;
                        produktvægt4 += ordrelinjer[ol].ordrevægt ?? 0;
                    }
                    else if (produktid5 == ordrelinjer[ol].produktid)
                    {
                        produktnavn5 = ordrelinjer[ol].produktnavn;
                        produktantal5 += ordrelinjer[ol].ordreantal ?? 0;
                        produktvægt5 += ordrelinjer[ol].ordrevægt ?? 0;
                    }
                    else if (produktid6 == ordrelinjer[ol].produktid)
                    {
                        produktnavn6 = ordrelinjer[ol].produktnavn;
                        produktantal6 += ordrelinjer[ol].ordreantal ?? 0;
                        produktvægt6 += ordrelinjer[ol].ordrevægt ?? 0;
                    }
                    else if (produktid7 == ordrelinjer[ol].produktid)
                    {
                        produktnavn7 = ordrelinjer[ol].produktnavn;
                        produktantal7 += ordrelinjer[ol].ordreantal ?? 0;
                        produktvægt7 += ordrelinjer[ol].ordrevægt ?? 0;
                    }
                    else if (produktid8 == ordrelinjer[ol].produktid)
                    {
                        produktnavn8 = ordrelinjer[ol].produktnavn;
                        produktantal8 += ordrelinjer[ol].ordreantal ?? 0;
                        produktvægt8 += ordrelinjer[ol].ordrevægt ?? 0;
                    }
                    else if (produktid9 == ordrelinjer[ol].produktid)
                    {
                        produktnavn9 = ordrelinjer[ol].produktnavn;
                        produktantal9 += ordrelinjer[ol].ordreantal ?? 0;
                        produktvægt9 += ordrelinjer[ol].ordrevægt ?? 0;
                    }
                }
            
                seddel.produktantal1 = produktantal1;
                seddel.produktvægt1 = produktvægt1;
                seddel.produktantal2 = produktantal2;
                seddel.produktvægt2 = produktvægt2;
                seddel.produktantal3 = produktantal3;
                seddel.produktvægt3 = produktvægt3;
                seddel.produktantal4 = produktantal4;
                seddel.produktvægt4 = produktvægt4;
                seddel.produktantal5 = produktantal5;
                seddel.produktvægt5 = produktvægt5;
                seddel.produktantal6 = produktantal6;
                seddel.produktvægt6 = produktvægt6;
                seddel.produktantal7 = produktantal7;
                seddel.produktvægt7 = produktvægt7;
                seddel.produktantal8 = produktantal8;
                seddel.produktvægt8 = produktvægt8;
                seddel.produktantal9 = produktantal9;
                seddel.produktvægt9 = produktvægt9;
            
                sedler.Add(seddel);
            }
            
            var hold = _dbContext.Hold.ToList();
            
            // Find og sæt holdene
            for (var a = 0; a < sedler.Count; a++)
            {
                sedler[a].produktid1 = produktid1;
                sedler[a].produktnavn1 = produktnavn1;
                sedler[a].produktid2 = produktid2;
                sedler[a].produktnavn2 = produktnavn2;
                sedler[a].produktid3 = produktid3;
                sedler[a].produktnavn3 = produktnavn3;
                sedler[a].produktid4 = produktid4;
                sedler[a].produktnavn4 = produktnavn4;
                sedler[a].produktid5 = produktid5;
                sedler[a].produktnavn5 = produktnavn5;
                sedler[a].produktid6 = produktid6;
                sedler[a].produktnavn6 = produktnavn6;
                sedler[a].produktid7 = produktid7;
                sedler[a].produktnavn7 = produktnavn7;
                sedler[a].produktid8 = produktid8;
                sedler[a].produktnavn8 = produktnavn8;
                sedler[a].produktid9 = produktid9;
                sedler[a].produktnavn9 = produktnavn9;
            
                for (var h = 0; h < hold.Count; h++)
                {
                    if (hold[h].rute_a == sedler[a].rute)
                    {
                        sedler[a].chauffør = hold[h].chauffør;
                        sedler[a].hjælpere = hold[h].hjælpere;
                        sedler[a].last = hold[h].last;
                    }
                    if (hold[h].rute_b == sedler[a].rute)
                    {
                        sedler[a].chauffør = hold[h].chauffør;
                        sedler[a].hjælpere = hold[h].hjælpere;
                        sedler[a].last = hold[h].last;
                    }
                    if (hold[h].rute_c == sedler[a].rute)
                    {
                        sedler[a].chauffør = hold[h].chauffør;
                        sedler[a].hjælpere = hold[h].hjælpere;
                        sedler[a].last = hold[h].last;
                    }
                    if (hold[h].rute_d == sedler[a].rute)
                    {
                        sedler[a].chauffør = hold[h].chauffør;
                        sedler[a].hjælpere = hold[h].hjælpere;
                        sedler[a].last = hold[h].last;
                    }
                    if (hold[h].rute_e == sedler[a].rute)
                    {
                        sedler[a].chauffør = hold[h].chauffør;
                        sedler[a].hjælpere = hold[h].hjælpere;
                        sedler[a].last = hold[h].last;
                    }
                    if (hold[h].rute_f == sedler[a].rute)
                    {
                        sedler[a].chauffør = hold[h].chauffør;
                        sedler[a].hjælpere = hold[h].hjælpere;
                        sedler[a].last = hold[h].last;
                    }
                }
            }

            var sorteretSedler = sedler
                .OrderBy(s => (s.rute ?? "").PadLeft(9, '0'))
                .ThenBy(s => s.vejnavn)
                .ThenBy(s => s.navn)
                .ThenBy(s => (s.husnr ?? "").PadLeft(9, '0'))
                .ToList();

            side = 0;
            lastetVægt = 0;
            lastetAntal = 0;
            senesteRute = "X";

            for (var s = 0; s < sorteretSedler.Count; s++)
            {
                var holdLast = (sorteretSedler[s].last ?? 99999) * 1000;

                var leveringsantal =
                    (sorteretSedler[s].produktantal1 ?? 0) +
                    (sorteretSedler[s].produktantal2 ?? 0) +
                    (sorteretSedler[s].produktantal3 ?? 0) +
                    (sorteretSedler[s].produktantal4 ?? 0) +
                    (sorteretSedler[s].produktantal5 ?? 0) +
                    (sorteretSedler[s].produktantal6 ?? 0) +
                    (sorteretSedler[s].produktantal7 ?? 0) +
                    (sorteretSedler[s].produktantal8 ?? 0) +
                    (sorteretSedler[s].produktantal9 ?? 0);

                var leveringsvægt =
                    (sorteretSedler[s].produktvægt1 ?? 0) +
                    (sorteretSedler[s].produktvægt2 ?? 0) +
                    (sorteretSedler[s].produktvægt3 ?? 0) +
                    (sorteretSedler[s].produktvægt4 ?? 0) +
                    (sorteretSedler[s].produktvægt5 ?? 0) +
                    (sorteretSedler[s].produktvægt6 ?? 0) +
                    (sorteretSedler[s].produktvægt7 ?? 0) +
                    (sorteretSedler[s].produktvægt8 ?? 0) +
                    (sorteretSedler[s].produktvægt9 ?? 0);

                if (sorteretSedler[s].rute != senesteRute || holdLast < lastetVægt + leveringsvægt)
                {
                    side += 1;
                    senesteRute = sorteretSedler[s].rute;
                    lastetVægt = 0;
                    lastetAntal = 0;
                }

                sorteretSedler[s].side = side;
                sorteretSedler[s].leveringsantal = leveringsantal;
                sorteretSedler[s].leveringsvægt = leveringsvægt;

                lastetVægt += leveringsvægt;
                lastetAntal += leveringsantal;
            }

            return await Task.FromResult(Ok(sorteretSedler));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under DrivePlan: {ex}");
            return NotFound("Fejlede under DrivePlan");
        }
    }
}
