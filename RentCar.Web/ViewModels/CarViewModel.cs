namespace RentCar.Web.ViewModels;

public class CarViewModel
{
    public string CarId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Transmission { get; set; } = string.Empty;
    public int NumberOfSeats { get; set; }
    public decimal PricePerDay { get; set; }
    public string? ImageUrl { get; set; }
    public List<string> ImageUrls { get; set; } = new();
}

