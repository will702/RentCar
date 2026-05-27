using System.ComponentModel.DataAnnotations;

namespace RentCar.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email harus diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password harus diisi")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

