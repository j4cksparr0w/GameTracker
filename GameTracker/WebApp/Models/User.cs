using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Models;

[Table("User")]
[Index("Username", Name = "UQ_User_Username", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Username")]
    public string Username { get; set; } = null!;

    [Required]
    [StringLength(150)]
    [EmailAddress(ErrorMessage = "Email is not valid.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = null!;

    [Required]
    [StringLength(64)]
    public string PasswordHash { get; set; } = null!;

    [Required]
    [StringLength(20)]
    [Display(Name = "Role")]
    public string Role { get; set; } = null!;

    [StringLength(80)]
    [Display(Name = "First name")]
    public string? FirstName { get; set; }

    [StringLength(80)]
    [Display(Name = "Last name")]
    public string? LastName { get; set; }

    [StringLength(30)]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }
}
