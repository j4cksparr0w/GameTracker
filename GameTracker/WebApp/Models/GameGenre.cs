using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

[Table("GameGenre")]
[Index("GameId", "GenreId", Name = "UQ_GameGenre_Game_Genre", IsUnique = true)]
public partial class GameGenre
{
    [Key]
    public int Id { get; set; }

    [Display(Name = "Game")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a game.")]
    public int GameId { get; set; }

    [Display(Name = "Genre")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a genre.")]
    public int GenreId { get; set; }

    [ValidateNever]
    public virtual Game Game { get; set; } = null!;

    [ValidateNever]
    public virtual Genre Genre { get; set; } = null!;
}
