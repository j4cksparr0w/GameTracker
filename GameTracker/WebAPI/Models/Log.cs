using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models;

[Table("Log")]
public partial class Log
{
    [Key]
    public int Id { get; set; }

    public DateTime Timestamp { get; set; }

    [StringLength(20)]
    public string Level { get; set; } = null!;

    [StringLength(1000)]
    public string Message { get; set; } = null!;
}
