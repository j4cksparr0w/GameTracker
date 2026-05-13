using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models;

[Table("Log")]
public partial class Log
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Level")]
    public string Level { get; set; } = null!;

    [Required]
    [StringLength(1000)]
    [Display(Name = "Message")]
    public string Message { get; set; } = null!;

    [Column(TypeName = "datetime2")]
    [Display(Name = "Timestamp")]
    public DateTime Timestamp { get; set; }
}
