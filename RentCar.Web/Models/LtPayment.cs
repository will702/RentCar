namespace RentCar.Web.Models;

/// <summary>
/// Payment Transaction entity - represents payment records for rentals
/// </summary>
public class LtPayment
{
    public string PaymentId { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;

    // Foreign key
    public string FkRentalId { get; set; } = string.Empty;

    // Navigation property
    public virtual TrRental Rental { get; set; } = null!;
}

