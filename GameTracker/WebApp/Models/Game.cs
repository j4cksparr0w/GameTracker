using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

[Table("Game")]
public partial class Game
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(200)]
    [Display(Name = "Name")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(2000)]
    [Display(Name = "Description")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Developer is required.")]
    [StringLength(150)]
    [Display(Name = "Developer")]
    public string Developer { get; set; } = null!;

    [Column(TypeName = "date")]
    [DataType(DataType.Date)]
    [Display(Name = "Release date")]
    public DateOnly? ReleaseDate { get; set; }

    [Range(0, 100, ErrorMessage = "Metacritic score must be between 0 and 100.")]
    [Display(Name = "Metacritic score")]
    public int? MetacriticScore { get; set; }

    [StringLength(500)]
    [Url(ErrorMessage = "Cover image URL must be a valid URL.")]
    [Display(Name = "Cover image URL")]
    public string? CoverImageUrl { get; set; }

    [Display(Name = "Game type")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a game type.")]
    public int GameTypeId { get; set; }

    [ValidateNever]
    public virtual GameType GameType { get; set; } = null!;

    [ValidateNever]
    public virtual ICollection<GameGenre> GameGenres { get; set; } = new List<GameGenre>();
}
