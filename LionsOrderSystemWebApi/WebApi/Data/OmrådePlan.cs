namespace WebApi.Data;

public class OmrådePlan
{
    public int id { get; set; }

    public int? område { get; set; }
    public string? rute { get; set; }
    public string? vejnavn { get; set; }

    public string? chauffør { get; set; }
    public string? hjælpere { get; set; }

    public int? samletvægt { get; set; }
    public int? samletantal { get; set; }

    public string? produktid1 { get; set; }
    public string? produktnavn1 { get; set; }
    public int? produktantal1 { get; set; }

    public string? produktid2 { get; set; }
    public string? produktnavn2 { get; set; }
    public int? produktantal2 { get; set; }

    public string? produktid3 { get; set; }
    public string? produktnavn3 { get; set; }
    public int? produktantal3 { get; set; }

    public string? produktid4 { get; set; }
    public string? produktnavn4 { get; set; }
    public int? produktantal4 { get; set; }

    public string? produktid5 { get; set; }
    public string? produktnavn5 { get; set; }
    public int? produktantal5 { get; set; }

    public string? produktid6 { get; set; }
    public string? produktnavn6 { get; set; }
    public int? produktantal6 { get; set; }

    public string? produktid7 { get; set; }
    public string? produktnavn7 { get; set; }
    public int? produktantal7 { get; set; }

    public string? produktid8 { get; set; }
    public string? produktnavn8 { get; set; }
    public int? produktantal8 { get; set; }

    public string? produktid9 { get; set; }
    public string? produktnavn9 { get; set; }
    public int? produktantal9 { get; set; }
}

public class OmrådePlanTemp
{
    public int? område { get; set; }
    public string? rute { get; set; }
    public string? vejnavn { get; set; }
    public string? produktid { get; set; }
    public string? produktnavn { get; set; }
    public int? produktvægt { get; set; }
    public int? ordreantal { get; set; }
    public int? ordrevægt { get; set; }
}

public class Areas
{
    public int? område { get; set; }
}

public class Roads
{
    public string? vejnavn { get; set; }
    public string? rute { get; set; }
}
