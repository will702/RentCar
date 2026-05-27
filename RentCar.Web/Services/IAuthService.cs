using RentCar.Web.Models;
using RentCar.Web.ViewModels;

namespace RentCar.Web.Services;

public interface IAuthService
{
    Task<MsCustomer?> RegisterAsync(RegisterViewModel model);
    Task<MsCustomer?> LoginAsync(string email, string password);
    string HashPassword(string password);
    bool VerifyPassword(string hashedPassword, string providedPassword);
}

