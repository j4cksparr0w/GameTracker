using System.ComponentModel.DataAnnotations;

namespace GameTracker.Business.Dtos;

public class GameDto
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Name")]
    public string Name { get; set; } = "";

    [Required]
    [StringLength(2000)]
    [Display(Name = "Description")]
    public string Description { get; set; } = "";

    [Required]
    [StringLength(150)]
    [Display(Name = "Developer")]
    public string Developer { get; set; } = "";

    [DataType(DataType.Date)]
    [Display(Name = "Release date")]
    public DateOnly? ReleaseDate { get; set; }

    [Range(0, 100)]
    [Display(Name = "Metacritic score")]
    public int? MetacriticScore { get; set; }

    [StringLength(500)]
    [Url]
    [Display(Name = "Cover image URL")]
    public string? CoverImageUrl { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Game type")]
    public int GameTypeId { get; set; }

    public string? GameTypeName { get; set; }
}