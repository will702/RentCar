using Microsoft.EntityFrameworkCore;
using RentCar.Web.Data;
using RentCar.Web.Models;
using RentCar.Web.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace RentCar.Web.Services;

public class AuthService : IAuthService
{
    private readonly RentCarDbContext _context;

    public AuthService(RentCarDbContext context)
    {
        _context = context;
    }

    public async Task<MsCustomer?> RegisterAsync(RegisterViewModel model)
    {
        // Check if email already exists
        var existingCustomer = await _context.MsCustomers
            .FirstOrDefaultAsync(c => c.Email == model.Email);

        if (existingCustomer != null)
        {
            return null; // Email already exists
        }

        var customer = new MsCustomer
        {
            CustomerId = Guid.NewGuid().ToString(),
            Email = model.Email,
            Password = HashPassword(model.Password),
            Name = model.Name,
            PhoneNumber = model.PhoneNumber,
            Address = model.Address,
            DriverLicenseNumber = model.DriverLicenseNumber
        };

        _context.MsCustomers.Add(customer);
        await _context.SaveChangesAsync();

        return customer;
    }

    public async Task<MsCustomer?> LoginAsync(string email, string password)
    {
        var customer = await _context.MsCustomers
            .FirstOrDefaultAsync(c => c.Email == email);

        if (customer == null)
        {
            return null;
        }

        if (!VerifyPassword(customer.Password, password))
        {
            return null;
        }

        return customer;
    }

    public string HashPassword(string password)
    {
        // Using SHA256 for password hashing (simple approach for exam)
        // In production, use ASP.NET Core Identity's PasswordHasher
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var hashOfInput = HashPassword(providedPassword);
        return hashOfInput == hashedPassword;
    }
}

