namespace RentCar.Web.ViewModels;

public class CarSearchViewModel
{
    public DateTime? PickupDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int? Year { get; set; } // null = all years
    public string? SortBy { get; set; } // "price_asc", "price_desc", "year_desc", "year_asc"
}

