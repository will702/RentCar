namespace RentCar.Web.Models;

/// <summary>
/// Master Car entity - represents cars available for rental
/// </summary>
public class MsCar
{
    public string CarId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public int NumberOfCarSeats { get; set; }
    public string Transmission { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public bool Status { get; set; } // true = available, false = unavailable

    // Navigation properties
    public virtual ICollection<TrRental> Rentals { get; set; } = new List<TrRental>();
    public virtual ICollection<TrMaintenance> Maintenances { get; set; } = new List<TrMaintenance>();
    public virtual ICollection<MsCarImages> CarImages { get; set; } = new List<MsCarImages>();
}

