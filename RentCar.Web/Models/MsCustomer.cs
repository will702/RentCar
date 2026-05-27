namespace RentCar.Web.Models;

/// <summary>
/// Master Customer entity - represents registered customers in the system
/// </summary>
public class MsCustomer
{
    public string CustomerId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string DriverLicenseNumber { get; set; } = string.Empty;

    // Navigation properties
    public virtual ICollection<TrRental> Rentals { get; set; } = new List<TrRental>();
}

