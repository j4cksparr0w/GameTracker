using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.AccessControl;

namespace GameTracker.Data.Entities;

[Table("Game")]
public partial class Game
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = null!;

    [Required]
    [StringLength(150)]
    public string Developer { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateOnly? ReleaseDate { get; set; }

    public int? MetacriticScore { get; set; }

    [StringLength(500)]
    public string? CoverImageUrl { get; set; }

    public int GameTypeId { get; set; }

    public virtual GameType GameType { get; set; } = null!;

    public virtual ICollection<GameGenre> GameGenres { get; set; } = new List<GameGenre>();
}