namespace RentCar.Web.Models;

/// <summary>
/// Rental Transaction entity - represents car rental transactions
/// </summary>
public class TrRental
{
    public string RentalId { get; set; } = string.Empty;
    public DateTime RentalDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public decimal TotalPrice { get; set; }
    public bool PaymentStatus { get; set; } // true = paid, false = unpaid

    // Foreign keys
    public string FkCustomerId { get; set; } = string.Empty;
    public string FkCarId { get; set; } = string.Empty;

    // Navigation properties
    public virtual MsCustomer Customer { get; set; } = null!;
    public virtual MsCar Car { get; set; } = null!;
    public virtual ICollection<LtPayment> Payments { get; set; } = new List<LtPayment>();
}

