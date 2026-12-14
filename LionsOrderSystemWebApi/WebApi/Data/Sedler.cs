using System.ComponentModel.DataAnnotations;

namespace WebApi.Data;

public class Sedler
{
    [Key]
    public required int ordreid { get; set; }

    public int? side { get; set; }

    public int? område { get; set; }
    public string? rute { get; set; }
    public string? navn { get; set; }
    public string? vejnavn { get; set; }
    public string? husnr { get; set; }
    public string? leveringsmetode { get; set; }
    public string? note { get; set; }
    public string? chauffør { get; set; }
    public string? hjælpere { get; set; }
    public int? last { get; set; }

    public int? leveveringsantal { get; set; }
    public int? leveveringsvægt { get; set; }

    public string? produktid1 { get; set; }
    public string? produktnavn1 { get; set; }
    public int? produktantal1 { get; set; }
    public int? produktvægt1 { get; set; }

    public string? produktid2 { get; set; }
    public string? produktnavn2 { get; set; }
    public int? produktantal2 { get; set; }
    public int? produktvægt2 { get; set; }

    public string? produktid3 { get; set; }
    public string? produktnavn3 { get; set; }
    public int? produktantal3 { get; set; }
    public int? produktvægt3 { get; set; }


    public string? produktid4 { get; set; }
    public string? produktnavn4 { get; set; }
    public int? produktantal4 { get; set; }
    public int? produktvægt4 { get; set; }


    public string? produktid5 { get; set; }
    public string? produktnavn5 { get; set; }
    public int? produktantal5 { get; set; }
    public int? produktvægt5 { get; set; }


    public string? produktid6 { get; set; }
    public string? produktnavn6 { get; set; }
    public int? produktantal6 { get; set; }
    public int? produktvægt6 { get; set; }


    public string? produktid7 { get; set; }
    public string? produktnavn7 { get; set; }
    public int? produktantal7 { get; set; }
    public int? produktvægt7 { get; set; }


    public string? produktid8 { get; set; }
    public string? produktnavn8 { get; set; }
    public int? produktantal8 { get; set; }
    public int? produktvægt8 { get; set; }


    public string? produktid9 { get; set; }
    public string? produktnavn9 { get; set; }
    public int? produktantal9 { get; set; }
    public int? produktvægt9 { get; set; }

}

public class SedlerTemp
{
    public required int ordreid { get; set; }
    public required int ordrelinjeid { get; set; }

    public string? navn { get; set; }
    public string? vejnavn { get; set; }
    public string? husnr { get; set; }
    public int? område { get; set; }
    public string? rute { get; set; }
    public string? leveringsmetode { get; set; }
    public string? note { get; set; }
    public string? produktid { get; set; }
    public string? produktnavn { get; set; }
    public int? produktvægt { get; set; }
    public int? ordreantal { get; set; }
    public int? ordrevægt { get; set; }
}
