using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

[Table("GameType")]
[Index("Name", Name = "UQ_GameType_Name", IsUnique = true)]
public partial class GameType
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100)]
    [Display(Name = "Name")]
    public string Name { get; set; } = null!;

    [ValidateNever]
    public virtual ICollection<Game> Games { get; set; } = new List<Game>();
}
