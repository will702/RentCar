namespace RentCar.Web.Models;

/// <summary>
/// Master Employee entity - represents employees who handle maintenance
/// </summary>
public class MsEmployee
{
    public string EmployeeId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    // Navigation properties
    public virtual ICollection<TrMaintenance> Maintenances { get; set; } = new List<TrMaintenance>();
}

