namespace RentCar.Web.ViewModels;

public class RentalHistoryViewModel
{
    public string RentalId { get; set; } = string.Empty;
    public DateTime RentalDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public string CarName { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public int TotalDays { get; set; }
    public decimal TotalPrice { get; set; }
    public bool PaymentStatus { get; set; }
}

