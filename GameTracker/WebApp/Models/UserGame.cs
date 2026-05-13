using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebApp.Models;

[Table("UserGame")]
public partial class UserGame
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [Display(Name = "Game")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a game.")]
    public int GameId { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Status")]
    public string Status { get; set; } = "Playing";

    [Range(1, 10, ErrorMessage = "Rating must be between 1 and 10.")]
    [Display(Name = "Rating")]
    public int? Rating { get; set; }

    [StringLength(2000)]
    [Display(Name = "Review")]
    public string? ReviewText { get; set; }

    [Display(Name = "Approved")]
    public bool IsApproved { get; set; }

    [Column(TypeName = "datetime2")]
    [Display(Name = "Reviewed at")]
    public DateTime? ReviewedAt { get; set; }

    [Column(TypeName = "datetime2")]
    [Display(Name = "Approved at")]
    public DateTime? ApprovedAt { get; set; }

    [ValidateNever]
    public virtual User User { get; set; } = null!;

    [ValidateNever]
    public virtual Game Game { get; set; } = null!;
}
