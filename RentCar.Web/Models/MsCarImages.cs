namespace RentCar.Web.Models;

/// <summary>
/// Master Car Images entity - stores image links for cars
/// </summary>
public class MsCarImages
{
    public string ImageCarId { get; set; } = string.Empty;
    public string ImageLink { get; set; } = string.Empty;

    // Foreign key
    public string FkCarId { get; set; } = string.Empty;

    // Navigation property
    public virtual MsCar Car { get; set; } = null!;
}

