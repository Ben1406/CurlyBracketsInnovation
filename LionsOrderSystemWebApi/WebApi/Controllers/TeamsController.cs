using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.Data;
using System.Text;
using TheArtOfDev.HtmlRenderer.PdfSharp;
using WebApi.Data;
using WebApi.Reports;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TeamsController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly SedlerFactory _sedlerFactory;

    public TeamsController()
    {
        _dbContext = new AppDbContext(new DbContextOptions<AppDbContext>());
        _sedlerFactory = new SedlerFactory();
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
                        into olx
                    from ol in olx.DefaultIfEmpty()
                    join p in _dbContext.Produkter on ol.produktid equals p.id
                        into px
                    from p in px.DefaultIfEmpty()
                    join a in _dbContext.Adresser on o.adresse equals a.betegnelse
                        into ax
                    from a in ax.DefaultIfEmpty()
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
                    into olx
                from ol in olx.DefaultIfEmpty()
                join p in _dbContext.Produkter on ol.produktid equals p.id
                    into px
                from p in px.DefaultIfEmpty()
                join a in _dbContext.Adresser on o.adresse equals a.betegnelse
                    into ax
                from a in ax.DefaultIfEmpty()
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

    [HttpGet("GetDrivePlan")]
    public async Task<ActionResult<List<Sedler>>> GetDrivePlan()
    {
        try
        {
            var sedler = _sedlerFactory.CreateAll();
            return await Task.FromResult(Ok(sedler));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetDrivePlan: {ex}");
            return NotFound("Fejlede under GetDrivePlan");
        }
    }

    [HttpGet("GenerateDrivePdf")]
    public async Task<IActionResult> GenerateDrivePdf()
    {
        var sedler = _sedlerFactory.CreateAll();

        var pdfConfig = new PdfGenerateConfig
        {
            PageSize = PageSize.A4,
            PageOrientation = PageOrientation.Landscape,
            MarginTop = 15,
            MarginBottom = 15,
            MarginLeft = 25,
            MarginRight = 25
        };

        var pdfDocument = new PdfDocument();
        var tableHtml = new StringBuilder();
        var pageHtml = "";

        var side = 0;
        var række = 0;
        var senesteSide = -1;

        var produktnavn1 = "";
        var produktantal1 = 0;
        var produktantalsum1 = 0;
        var produktvægtsum1 = 0;
        var produktnavn2 = "";
        var produktantal2 = 0;
        var produktantalsum2 = 0;
        var produktvægtsum2 = 0;
        var produktnavn3 = "";
        var produktantal3 = 0;
        var produktantalsum3 = 0;
        var produktvægtsum3 = 0;
        var produktnavn4 = "";
        var produktantal4 = 0;
        var produktantalsum4 = 0;
        var produktvægtsum4 = 0;
        var produktnavn5 = "";
        var produktantal5 = 0;
        var produktantalsum5 = 0;
        var produktvægtsum5 = 0;

        var leveringsantalsum = 0;
        var leveringsvægtsum = 0;

        var chauffør = "";
        var hjælpere = "";
        var område = 0;
        var rute = "";

        for (var s = 0; s < sedler.Count; s++)
        {
            side = (sedler[s].side ?? 0);

            if (side != senesteSide)
            {
                if (!string.IsNullOrEmpty(tableHtml.ToString()))
                {
                    AddPage(pdfDocument, pdfConfig, tableHtml, pageHtml,
                        chauffør,
                        hjælpere,
                        område,
                        rute,
                        produktnavn1,
                        produktnavn2,
                        produktnavn3,
                        produktnavn4,
                        produktnavn5,
                        produktantalsum1,
                        produktantalsum2,
                        produktantalsum3,
                        produktantalsum4,
                        produktantalsum5,
                        leveringsantalsum,
                        leveringsvægtsum);
                }

                senesteSide = side;
                række = 0;

                produktantalsum1 = 0;
                produktvægtsum1 = 0;
                produktantalsum2 = 0;
                produktvægtsum2 = 0;
                produktantalsum3 = 0;
                produktvægtsum3 = 0;
                produktantalsum4 = 0;
                produktvægtsum4 = 0;
                produktantalsum5 = 0;
                produktvægtsum5 = 0;

                leveringsantalsum = 0;
                leveringsvægtsum = 0;

                pageHtml = initHtml;
                tableHtml.Clear();
            }

            produktnavn1 = sedler[s].produktnavn1 ?? "";
            produktantal1 = sedler[s].produktantal1 ?? 0;
            produktantalsum1 += (sedler[s].produktantal1 ?? 0);
            produktvægtsum1 += (sedler[s].produktvægt1 ?? 0);
            produktnavn2 = sedler[s].produktnavn2 ?? "";
            produktantal2 = sedler[s].produktantal2 ?? 0;
            produktantalsum2 += (sedler[s].produktantal2 ?? 0);
            produktvægtsum2 += (sedler[s].produktvægt2 ?? 0);
            produktnavn3 = sedler[s].produktnavn3 ?? "";
            produktantal3 = sedler[s].produktantal3 ?? 0;
            produktantalsum3 += (sedler[s].produktantal3 ?? 0);
            produktvægtsum3 += (sedler[s].produktvægt3 ?? 0);
            produktnavn4 = sedler[s].produktnavn4 ?? "";
            produktantal4 = sedler[s].produktantal4 ?? 0;
            produktantalsum4 += (sedler[s].produktantal4 ?? 0);
            produktvægtsum4 += (sedler[s].produktvægt4 ?? 0);
            produktnavn5 = sedler[s].produktnavn5 ?? "";
            produktantal5 = sedler[s].produktantal5 ?? 0;
            produktantalsum5 += (sedler[s].produktantal5 ?? 0);
            produktvægtsum5 += (sedler[s].produktvægt5 ?? 0);

            leveringsantalsum +=
                (sedler[s].produktantal1 ?? 0) +
                (sedler[s].produktantal2 ?? 0) +
                (sedler[s].produktantal3 ?? 0) +
                (sedler[s].produktantal4 ?? 0) +
                (sedler[s].produktantal5 ?? 0);

            leveringsvægtsum +=
                (sedler[s].produktvægt1 ?? 0) +
                (sedler[s].produktvægt2 ?? 0) +
                (sedler[s].produktvægt3 ?? 0) +
                (sedler[s].produktvægt4 ?? 0) +
                (sedler[s].produktvægt5 ?? 0);

            chauffør = sedler[s].chauffør ?? "";
            hjælpere = sedler[s].hjælpere ?? "";
            område = sedler[s].område ?? 0;
            rute = sedler[s].rute ?? "";

            række += 1;

            var navn = sedler[s].navn ?? "";
            var vejnavn = sedler[s].vejnavn ?? "";
            var husnr = sedler[s].husnr ?? "";
            var leveringsantal = sedler[s].leveringsantal ?? 0;
            var leveringsvægt = sedler[s].leveringsvægt ?? 0;
            var leveringsmetode = sedler[s].leveringsmetode ?? "";
            var note = sedler[s].note ?? "";

            // første række på side?
            if (række == 1)
            {
                AddHeader(tableHtml, pageHtml,
                        produktnavn1,
                        produktnavn2,
                        produktnavn3,
                        produktnavn4,
                        produktnavn5);
            }

            AddRow(tableHtml, pageHtml, navn, vejnavn, husnr, leveringsmetode, note,
                        produktnavn1,
                        produktnavn2,
                        produktnavn3,
                        produktnavn4,
                        produktnavn5,
                        produktantal1,
                        produktantal2,
                        produktantal3,
                        produktantal4,
                        produktantal5,
                        leveringsantal,
                        leveringsvægt);

            // Sidste side?
            if (s == sedler.Count - 1)
            {
                if (!string.IsNullOrEmpty(tableHtml.ToString()))
                {
                    AddPage(pdfDocument, pdfConfig, tableHtml, pageHtml,
                        chauffør,
                        hjælpere,
                        område,
                        rute,
                        produktnavn1,
                        produktnavn2,
                        produktnavn3,
                        produktnavn4,
                        produktnavn5,
                        produktantalsum1,
                        produktantalsum2,
                        produktantalsum3,
                        produktantalsum4,
                        produktantalsum5,
                        leveringsantalsum,
                        leveringsvægtsum);
                }
            }
        }

        if (pdfDocument.PageCount > 0)
        {
            var font = new XFont("Arial", 9);
            var totalPages = pdfDocument.PageCount;

            for (var i = 0; i < totalPages; i++)
            {
                var page = pdfDocument.Pages[i];
                using var gfx = XGraphics.FromPdfPage(page);

                var text = $"Side {i + 1} af {totalPages}";

                var rect = new XRect(0, 0, page.Width.Point - 0, page.Height.Point - 20);
                gfx.DrawString(text, font, XBrushes.Black, rect, XStringFormats.BottomCenter);
            }

            using var stream = new MemoryStream();
            pdfDocument.Save(stream, false);
            byte[] pdfBytes = stream.ToArray();

            return File(pdfBytes, "application/pdf", "Køresedler.pdf");
        }

        return NotFound("Fejlede under GenerateDrivePdf");
    }

    private void AddHeader(StringBuilder tableHtml, string pageHtml, string produktnavn1, string produktnavn2, string produktnavn3, string produktnavn4, string produktnavn5)
    {
        tableHtml.AppendLine(@"<tr>");
        tableHtml.AppendLine(@"<th style=""text-align: left; width: 120px;"">Navn</th>");
        tableHtml.AppendLine(@"<th style=""text-align: left; width: 70px;"">Vej</th>");
        tableHtml.AppendLine(@"<th style=""text-align: center; width: 35px;"">Husnr</th>");
        if (!string.IsNullOrEmpty(produktnavn1)) tableHtml.AppendLine(@$"<th style=""text-align: center; width: 55px;"">{produktnavn1}</th>");
        if (!string.IsNullOrEmpty(produktnavn2)) tableHtml.AppendLine(@$"<th style=""text-align: center; width: 55px;"">{produktnavn2}</th>");
        if (!string.IsNullOrEmpty(produktnavn3)) tableHtml.AppendLine(@$"<th style=""text-align: center; width: 55px;"">{produktnavn3}</th>");
        if (!string.IsNullOrEmpty(produktnavn4)) tableHtml.AppendLine(@$"<th style=""text-align: center; width: 55px;"">{produktnavn4}</th>");
        if (!string.IsNullOrEmpty(produktnavn5)) tableHtml.AppendLine(@$"<th style=""text-align: center; width: 55px;"">{produktnavn5}</th>");
        tableHtml.AppendLine(@"<th style=""text-align: center; width: 40px;"">Antal</th>");
        tableHtml.AppendLine(@"<th style=""text-align: center; width: 40px;"">Vægt</th>");
        tableHtml.AppendLine(@"<th style=""text-align: left; width: 90px;"">Levering</th>");
        tableHtml.AppendLine(@"<th style=""text-align: left; width: 90px;"">Note</th>");
        tableHtml.AppendLine(@"</tr>");
    }

    private void AddRow(StringBuilder tableHtml, string pageHtml, string navn, string vejnavn, string husnr, string leveringsmetode, string note, string produktnavn1, string produktnavn2, string produktnavn3, string produktnavn4, string produktnavn5, int? produktantal1, int? produktantal2, int? produktantal3, int? produktantal4, int? produktantal5, int? leveringsantal, int? leveringsvægt)
    {
        var valAntal1 = produktantal1 > 0 ? produktantal1 : null;
        var valAntal2 = produktantal2 > 0 ? produktantal2 : null;
        var valAntal3 = produktantal3 > 0 ? produktantal3 : null;
        var valAntal4 = produktantal4 > 0 ? produktantal4 : null;
        var valAntal5 = produktantal5 > 0 ? produktantal5 : null;
        var valLevAntal = leveringsantal > 0 ? leveringsantal : null;
        var valLevVægt = leveringsvægt > 0 ? leveringsvægt / 1000 : null;

        tableHtml.AppendLine(@"<tr>");
        tableHtml.AppendLine(@$"<td style=""text-align: left; width: 120px;"">{navn}</td>");
        tableHtml.AppendLine(@$"<td style=""text-align: left; width: 70px;"">{vejnavn}</td>");
        tableHtml.AppendLine(@$"<td style=""text-align: center; width: 35px;"">{husnr}</td>");
        if (!string.IsNullOrEmpty(produktnavn1)) tableHtml.AppendLine(@$"<td style=""text-align: center; width: 55px; font-weight: bold;"">{valAntal1}</td>");
        if (!string.IsNullOrEmpty(produktnavn2)) tableHtml.AppendLine(@$"<td style=""text-align: center; width: 55px; font-weight: bold;"">{valAntal2}</td>");
        if (!string.IsNullOrEmpty(produktnavn3)) tableHtml.AppendLine(@$"<td style=""text-align: center; width: 55px; font-weight: bold;"">{valAntal3}</td>");
        if (!string.IsNullOrEmpty(produktnavn4)) tableHtml.AppendLine(@$"<td style=""text-align: center; width: 55px; font-weight: bold;"">{valAntal4}</td>");
        if (!string.IsNullOrEmpty(produktnavn5)) tableHtml.AppendLine(@$"<td style=""text-align: center; width: 55px; font-weight: bold;"">{valAntal5}</td>");
        tableHtml.AppendLine(@$"<td style=""text-align: center; width: 40px; background-color: yellow;"">{valLevAntal}</td>");
        tableHtml.AppendLine(@$"<td style=""text-align: center; width: 40px;"">{valLevVægt}</td>");
        tableHtml.AppendLine(@$"<td style=""text-align: left; width: 90px;"">{leveringsmetode}</td>");
        tableHtml.AppendLine(@$"<td style=""text-align: left; width: 90px;"">{note}</td>");
        tableHtml.AppendLine(@"</tr>");
    }

    private void AddPage(PdfDocument pdfDocument, PdfGenerateConfig pdfConfig, StringBuilder tableHtml, string pageHtml, string chauffør, string hjælpere, int område, string rute, string produktnavn1, string produktnavn2, string produktnavn3, string produktnavn4, string produktnavn5, int? produktantalsum1, int? produktantalsum2, int? produktantalsum3, int? produktantalsum4, int? produktantalsum5, int? leveringsantalsum, int? leveringsvægtsum)
    {
        var valAntal1 = produktantalsum1 > 0 ? produktantalsum1 : null;
        var valAntal2 = produktantalsum2 > 0 ? produktantalsum2 : null;
        var valAntal3 = produktantalsum3 > 0 ? produktantalsum3 : null;
        var valAntal4 = produktantalsum4 > 0 ? produktantalsum4 : null;
        var valAntal5 = produktantalsum5 > 0 ? produktantalsum5 : null;
        var valLevAntal = leveringsantalsum > 0 ? leveringsantalsum : null;
        var valLevVægt = leveringsvægtsum > 0 ? leveringsvægtsum / 1000 : null;

        tableHtml.AppendLine(@"<tr>");
        tableHtml.AppendLine(@$"<td style=""border-width: 0px; width: 120px;""></td>");
        tableHtml.AppendLine(@$"<td style=""border-width: 0px; width: 70px;""></td>");
        tableHtml.AppendLine(@$"<td style=""border-width: 0px; width: 35px;""></td>");
        if (!string.IsNullOrEmpty(produktnavn1)) tableHtml.AppendLine(@$"<td style=""border-width: 3px; text-align: center; width: 55px; font-weight: bold;"">{valAntal1}</td>");
        if (!string.IsNullOrEmpty(produktnavn2)) tableHtml.AppendLine(@$"<td style=""border-width: 3px; text-align: center; width: 55px; font-weight: bold;"">{valAntal2}</td>");
        if (!string.IsNullOrEmpty(produktnavn3)) tableHtml.AppendLine(@$"<td style=""border-width: 3px; text-align: center; width: 55px; font-weight: bold;"">{valAntal3}</td>");
        if (!string.IsNullOrEmpty(produktnavn4)) tableHtml.AppendLine(@$"<td style=""border-width: 3px; text-align: center; width: 55px; font-weight: bold;"">{valAntal4}</td>");
        if (!string.IsNullOrEmpty(produktnavn5)) tableHtml.AppendLine(@$"<td style=""border-width: 3px; text-align: center; width: 55px; font-weight: bold;"">{valAntal5}</td>");
        tableHtml.AppendLine(@$"<td style=""border-width: 3px; text-align: center; width: 40px; background-color: yellow;"">{valLevAntal}</td>");
        tableHtml.AppendLine(@$"<td style=""border-width: 3px; text-align: center; width: 40px;"">{valLevVægt}</td>");
        tableHtml.AppendLine(@$"<td style=""border-width: 0px; width: 90px;""></td>");
        tableHtml.AppendLine(@$"<td style=""border-width: 0px; width: 90px;""></td>");
        tableHtml.AppendLine(@"</tr>");

        var headerHtml = new StringBuilder();
        headerHtml.AppendLine("<table>");
        headerHtml.AppendLine(@"<tr>");
        headerHtml.AppendLine(@$"<td style=""font-weight: bold; width: 200px; text-align: left;"">{chauffør}</td>");
        headerHtml.AppendLine(@$"<td style=""font-weight: normal; width: 70px; text-align: right;"">Område</td>");
        headerHtml.AppendLine(@$"<td style=""font-weight: bold; width: 50px; border: 3px solid lightgray; text-align: center;"">{område}</td>");
        headerHtml.AppendLine(@$"<td style=""font-weight: normal; width: 70px; text-align: right;"">Rute</td>");
        headerHtml.AppendLine(@$"<td style=""font-weight: bold; width: 50px; border: 3px solid lightgray; text-align: center;"">{rute}</td>");
        headerHtml.AppendLine(@$"<td style=""font-weight: normal; width: 300px; text-align: right;"">{hjælpere}</td>");
        headerHtml.AppendLine("</tr>");
        headerHtml.AppendLine("</table>");

        pageHtml = pageHtml.Replace("#header#", headerHtml.ToString());
        pageHtml = pageHtml.Replace("#table#", tableHtml.ToString());
        PdfGenerator.AddPdfPages(pdfDocument, pageHtml, pdfConfig);
    }

    private static string styleCss = @"
.drive-header {
    font-size: 20px;
    font-weight: normal;
    padding: 0px 0px 6px 6px;
}

.drive-header span {
    display: inline-block;
}

.drive-container {
    text-align: left;
    font-size: 14px;
    font-weight: normal;
}

.drive-table th {
    background-color: lightgray;
    height: 40px;
}

.drive-table td {
    height: 36px;
}

.drive-table th, .drive-table td {
    padding: 0px 2px 0px 2px;
    border: 1px solid rgba(255, 255, 255, 0.35);
    font-weight: normal;
}
    ";

    private static string initHtml = @$"
<!Doctype html>
<html lang=""da"">
<head>
<meta charset=""UTF-8"">
<title>Køresedler</title>
<style>
{styleCss}
</style>
</head>
<body>
<div class=""drive-header"">
#header#
</div>
<div class=""drive-container"">
<Table class=""drive-table"">""
#table#
</table>
</div>
</body>
</html>
";

}
