using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApi.Data;

[Table("betaling")]
[PrimaryKey("id")]
public class Betalinger
{
    [Key]
    public required int id { get; set; }

    public bool bank { get; set; }
    public bool mobilepay { get; set; }
    public bool kreditkort { get; set; }
    public bool kontant { get; set; }
}
