using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GameTracker.Data.Entities;

[Table("GameGenre")]
[Index("GameId", "GenreId", Name = "UQ_GameGenre_Game_Genre", IsUnique = true)]
public partial class GameGenre
{
    [Key]
    public int Id { get; set; }

    public int GameId { get; set; }

    public int GenreId { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual Genre Genre { get; set; } = null!;
}