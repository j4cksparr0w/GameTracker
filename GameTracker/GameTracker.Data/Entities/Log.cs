using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameTracker.Data.Entities;

[Table("Log")]
public partial class Log
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Level { get; set; } = null!;

    [Required]
    [StringLength(1000)]
    public string Message { get; set; } = null!;

    [Column(TypeName = "datetime2")]
    public DateTime Timestamp { get; set; }
}