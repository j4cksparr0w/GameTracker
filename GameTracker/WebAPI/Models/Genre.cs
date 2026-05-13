using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models;

[Table("Genre")]
[Index("Name", Name = "UQ_Genre_Name", IsUnique = true)]
public partial class Genre
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [InverseProperty("Genre")]
    public virtual ICollection<GameGenre> GameGenres { get; set; } = new List<GameGenre>();
}
