using System.ComponentModel.DataAnnotations;

namespace WebApi.Data;

public class Sedler
{
    [Key]
    public required int id { get; set; }

    public required int side { get; set; }

    public required string rute { get; set; } = null!;
    public required string navn { get; set; } = null!;
    public required string vejnavn { get; set; } = null!;
    public required string husnr { get; set; } = null!;
    public required string leveringsmetode { get; set; } = null!;
    public string? note { get; set; }
    public string? chauffør { get; set; }
    public string? hjælpere { get; set; }
    public int? last { get; set; }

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

public class SedlerTemp
{
    public required string navn { get; set; } = null!;
    public required string vejnavn { get; set; } = null!;
    public required string husnr { get; set; } = null!;
    public required string rute { get; set; } = null!;
    public required string leveringsmetode { get; set; } = null!;
    public string? note { get; set; }
    public string? produktid { get; set; }
    public string? produktnavn { get; set; }
    public int? produktvægt { get; set; }
    public int? ordreantal { get; set; }
    public int? ordrevægt { get; set; }
}
