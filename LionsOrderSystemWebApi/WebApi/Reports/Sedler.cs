
using Microsoft.EntityFrameworkCore;
using WebApi.Data;

namespace WebApi.Reports;

internal sealed class SedlerFactory
{
    private readonly AppDbContext _dbContext;

    public SedlerFactory()
    {
        _dbContext = new AppDbContext(new DbContextOptions<AppDbContext>());
    }

    public List<Sedler> CreateAll()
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
        var ordrer = (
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
        .ToList();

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
                .OrderBy(ol => ol.ordrelinjeid)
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

        return sorteretSedler;
    }
}
