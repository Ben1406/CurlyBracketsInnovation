using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApi.Data;

[Table("hold")]
[PrimaryKey("id")]
public class Hold
{
    [Key]
    public required int id { get; set; }

    public required string chauffør { get; set; } = null!;
    public string? telefon { get; set; }
    public int? last { get; set; }
    public string? hjælpere { get; set; }
    public string? rute_a { get; set; }
    public string? rute_b { get; set; }
    public string? rute_c { get; set; }
    public string? rute_d { get; set; }
    public string? rute_e { get; set; }
    public string? rute_f { get; set; }

    [NotMapped]
    public int? ordrevægt { get; set; }
}
