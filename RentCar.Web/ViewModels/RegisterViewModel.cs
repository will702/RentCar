using System.ComponentModel.DataAnnotations;

namespace RentCar.Web.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Nama lengkap harus diisi")]
    [Display(Name = "Nama Lengkap")]
    [StringLength(200, ErrorMessage = "Nama lengkap maksimal 200 karakter")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email harus diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    [Display(Name = "Email")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password harus diisi")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password minimal 6 karakter")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password harus diisi")]
    [DataType(DataType.Password)]
    [Display(Name = "Re-Password")]
    [Compare("Password", ErrorMessage = "Password dan konfirmasi password tidak sama")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nomor telefon harus diisi")]
    [Display(Name = "Nomor Telefon")]
    [StringLength(50)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alamat harus diisi")]
    [Display(Name = "Alamat")]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "Nomor SIM")]
    [StringLength(100)]
    public string DriverLicenseNumber { get; set; } = string.Empty;
}

