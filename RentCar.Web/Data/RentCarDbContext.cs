using Microsoft.EntityFrameworkCore;
using RentCar.Web.Models;

namespace RentCar.Web.Data;

/// <summary>
/// Entity Framework Core DbContext for RentCar application
/// </summary>
public class RentCarDbContext : DbContext
{
    public RentCarDbContext(DbContextOptions<RentCarDbContext> options) : base(options)
    {
    }

    // DbSets for all entities
    public DbSet<MsCustomer> MsCustomers { get; set; }
    public DbSet<MsCar> MsCars { get; set; }
    public DbSet<TrRental> TrRentals { get; set; }
    public DbSet<LtPayment> LtPayments { get; set; }
    public DbSet<MsCarImages> MsCarImages { get; set; }
    public DbSet<MsEmployee> MsEmployees { get; set; }
    public DbSet<TrMaintenance> TrMaintenances { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure MsCustomer
        modelBuilder.Entity<MsCustomer>(entity =>
        {
            entity.ToTable("MsCustomer");
            entity.HasKey(e => e.CustomerId);
            entity.Property(e => e.CustomerId)
                .HasColumnName("Customer_id")
                .HasMaxLength(36)
                .IsRequired();
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsRequired();
            entity.Property(e => e.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(50);
            entity.Property(e => e.Address)
                .HasMaxLength(500);
            entity.Property(e => e.DriverLicenseNumber)
                .HasColumnName("driver_license_number")
                .HasMaxLength(100);

            // Unique constraint on email
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Configure MsCar
        modelBuilder.Entity<MsCar>(entity =>
        {
            entity.ToTable("MsCar");
            entity.HasKey(e => e.CarId);
            entity.Property(e => e.CarId)
                .HasColumnName("Car_id")
                .HasMaxLength(36)
                .IsRequired();
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsRequired();
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.Year)
                .IsRequired();
            entity.Property(e => e.LicensePlate)
                .HasColumnName("license_plate")
                .HasMaxLength(50);
            entity.Property(e => e.NumberOfCarSeats)
                .HasColumnName("number_of_car_seats")
                .IsRequired();
            entity.Property(e => e.Transmission)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.PricePerDay)
                .HasColumnName("price_per_day")
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            entity.Property(e => e.Status)
                .IsRequired();
        });

        // Configure TrRental
        modelBuilder.Entity<TrRental>(entity =>
        {
            entity.ToTable("TrRental");
            entity.HasKey(e => e.RentalId);
            entity.Property(e => e.RentalId)
                .HasColumnName("Rental_id")
                .HasMaxLength(36)
                .IsRequired();
            entity.Property(e => e.RentalDate)
                .HasColumnName("rental_date")
                .HasColumnType("datetime2")
                .IsRequired();
            entity.Property(e => e.ReturnDate)
                .HasColumnName("return_date")
                .HasColumnType("datetime2")
                .IsRequired();
            entity.Property(e => e.TotalPrice)
                .HasColumnName("total_price")
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            entity.Property(e => e.PaymentStatus)
                .HasColumnName("payment_status")
                .IsRequired();
            entity.Property(e => e.FkCustomerId)
                .HasColumnName("FK_customer_id")
                .HasMaxLength(36)
                .IsRequired();
            entity.Property(e => e.FkCarId)
                .HasColumnName("FK_car_id")
                .HasMaxLength(36)
                .IsRequired();

            // Relationships
            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Rentals)
                .HasForeignKey(e => e.FkCustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Car)
                .WithMany(c => c.Rentals)
                .HasForeignKey(e => e.FkCarId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure LtPayment
        modelBuilder.Entity<LtPayment>(entity =>
        {
            entity.ToTable("LtPayment");
            entity.HasKey(e => e.PaymentId);
            entity.Property(e => e.PaymentId)
                .HasColumnName("Payment_id")
                .HasMaxLength(36)
                .IsRequired();
            entity.Property(e => e.PaymentDate)
                .HasColumnName("payment_date")
                .HasColumnType("datetime2")
                .IsRequired();
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            entity.Property(e => e.PaymentMethod)
                .HasColumnName("payment_method")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.FkRentalId)
                .HasColumnName("FK_rental_id")
                .HasMaxLength(36)
                .IsRequired();

            // Relationship
            entity.HasOne(e => e.Rental)
                .WithMany(r => r.Payments)
                .HasForeignKey(e => e.FkRentalId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure MsCarImages
        modelBuilder.Entity<MsCarImages>(entity =>
        {
            entity.ToTable("MsCarImages");
            entity.HasKey(e => e.ImageCarId);
            entity.Property(e => e.ImageCarId)
                .HasColumnName("Image_car_id")
                .HasMaxLength(36)
                .IsRequired();
            entity.Property(e => e.ImageLink)
                .HasColumnName("image_link")
                .HasMaxLength(2000)
                .IsRequired();
            entity.Property(e => e.FkCarId)
                .HasColumnName("FK_Car_id")
                .HasMaxLength(36)
                .IsRequired();

            // Relationship
            entity.HasOne(e => e.Car)
                .WithMany(c => c.CarImages)
                .HasForeignKey(e => e.FkCarId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure MsEmployee
        modelBuilder.Entity<MsEmployee>(entity =>
        {
            entity.ToTable("MsEmployee");
            entity.HasKey(e => e.EmployeeId);
            entity.Property(e => e.EmployeeId)
                .HasColumnName("Employee_id")
                .HasMaxLength(36)
                .IsRequired();
            entity.Property(e => e.Name)
                .HasMaxLength(4000)
                .IsRequired();
            entity.Property(e => e.Position)
                .HasMaxLength(4000)
                .IsRequired();
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(36);
        });

        // Configure TrMaintenance
        modelBuilder.Entity<TrMaintenance>(entity =>
        {
            entity.ToTable("TrMaintenance");
            entity.HasKey(e => e.MaintenanceId);
            entity.Property(e => e.MaintenanceId)
                .HasColumnName("Maintenance_id")
                .HasMaxLength(36)
                .IsRequired();
            entity.Property(e => e.MaintenanceDate)
                .HasColumnName("maintenance_date")
                .HasColumnType("datetime2")
                .IsRequired();
            entity.Property(e => e.Description)
                .HasMaxLength(4000)
                .IsRequired();
            entity.Property(e => e.Cost)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            entity.Property(e => e.FkCarId)
                .HasColumnName("FK_car_id")
                .HasMaxLength(36)
                .IsRequired();
            entity.Property(e => e.FkEmployeeId)
                .HasColumnName("FK_employee_id")
                .HasMaxLength(36)
                .IsRequired();

            // Relationships
            entity.HasOne(e => e.Car)
                .WithMany(c => c.Maintenances)
                .HasForeignKey(e => e.FkCarId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Employee)
                .WithMany(emp => emp.Maintenances)
                .HasForeignKey(e => e.FkEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

