using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models;

[Table("GameType")]
[Index("Name", Name = "UQ_GameType_Name", IsUnique = true)]
public partial class GameType
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [InverseProperty("GameType")]
    public virtual ICollection<Game> Games { get; set; } = new List<Game>();
}
