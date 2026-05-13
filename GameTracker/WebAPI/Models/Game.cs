using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models;

[Table("Game")]
[Index("Name", Name = "UQ_Game_Name", IsUnique = true)]
public partial class Game
{
    [Key]
    public int Id { get; set; }

    [StringLength(150)]
    public string Name { get; set; } = null!;

    [StringLength(1000)]
    public string Description { get; set; } = null!;

    [StringLength(150)]
    public string Developer { get; set; } = null!;

    public DateOnly? ReleaseDate { get; set; }

    public int? MetacriticScore { get; set; }

    [StringLength(500)]
    public string? CoverImageUrl { get; set; }

    public int GameTypeId { get; set; }

    [InverseProperty("Game")]
    public virtual ICollection<GameGenre> GameGenres { get; set; } = new List<GameGenre>();

    [ForeignKey("GameTypeId")]
    [InverseProperty("Games")]
    public virtual GameType GameType { get; set; } = null!;
}
