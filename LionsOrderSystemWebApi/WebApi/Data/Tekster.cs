using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApi.Data;

[Table("tekster")]
[PrimaryKey("id")]
public class Tekster
{
    [Key]
    public required int id { get; set; }

    public string? tekst { get; set; }
}
