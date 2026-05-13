using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels;

public class ProfileViewModel
{
    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Display(Name = "First name")]
    public string? FirstName { get; set; }

    [Display(Name = "Last name")]
    public string? LastName { get; set; }

    [Phone, Display(Name = "Phone")]
    public string? Phone { get; set; }
}
