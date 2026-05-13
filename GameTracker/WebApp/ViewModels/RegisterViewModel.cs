using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels;

public class RegisterViewModel
{
    [Required, StringLength(50), Display(Name = "Username")]
    public string Username { get; set; } = "";

    [Required, StringLength(150), EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = "";

    [StringLength(80), Display(Name = "First name")]
    public string? FirstName { get; set; }

    [StringLength(80), Display(Name = "Last name")]
    public string? LastName { get; set; }

    [StringLength(30), Phone, Display(Name = "Phone")]
    public string? Phone { get; set; }

    [Required, DataType(DataType.Password), MinLength(6), Display(Name = "Password")]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}
