namespace RentCar.Web.Models;

/// <summary>
/// Maintenance Transaction entity - represents car maintenance records
/// </summary>
public class TrMaintenance
{
    public string MaintenanceId { get; set; } = string.Empty;
    public DateTime MaintenanceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }

    // Foreign keys
    public string FkCarId { get; set; } = string.Empty;
    public string FkEmployeeId { get; set; } = string.Empty;

    // Navigation properties
    public virtual MsCar Car { get; set; } = null!;
    public virtual MsEmployee Employee { get; set; } = null!;
}

