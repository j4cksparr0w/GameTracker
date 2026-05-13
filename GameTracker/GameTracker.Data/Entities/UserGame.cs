using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameTracker.Data.Entities;

[Table("UserGame")]
public partial class UserGame
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameId { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Playing";

    public int? Rating { get; set; }

    [StringLength(2000)]
    public string? ReviewText { get; set; }

    public bool IsApproved { get; set; }

    [Column(TypeName = "datetime2")]
    public DateTime? ReviewedAt { get; set; }

    [Column(TypeName = "datetime2")]
    public DateTime? ApprovedAt { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual Game Game { get; set; } = null!;
}